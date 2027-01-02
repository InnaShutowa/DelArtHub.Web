using System.Security.Cryptography;
using System.Text;
using DelArtHub.Data;
using DelArtHub.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Web.Authorization;

internal sealed class AdminSessions(
    AdminIdentityDbContext db,
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn,
    AdminTokens tokens)
{
    public async Task<AdminTokens.TokenResponse> StartAsync(IdentityUser user, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var expired = await db.RefreshTokens.Where(x => x.ExpiresAtUtc <= now)
            .OrderBy(x => x.ExpiresAtUtc).Take(500).ToListAsync(cancellationToken);
        if (expired.Count > 0)
        {
            db.RefreshTokens.RemoveRange(expired);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // A concurrent login already removed expired tokens.
                db.ChangeTracker.Clear();
            }
        }

        var response = AddPair(user, now.AddDays(14));
        await db.SaveChangesAsync(cancellationToken);
        return response;
    }

    public async Task<AdminTokens.TokenResponse?> RefreshAsync(string value, CancellationToken cancellationToken)
    {
        var hash = Hash(value);
        var current = await db.RefreshTokens.SingleOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);
        if (current == null || current.ExpiresAtUtc <= DateTime.UtcNow.AddSeconds(1))
        {
            return null;
        }

        var user = await users.FindByIdAsync(current.UserId);
        if (user?.SecurityStamp == null || current.SessionVersion != AdminTokens.SessionVersion(user))
        {
            return null;
        }

        if (current.ConsumedAtUtc != null)
        {
            await RevokeReplayedSessionAsync(current);
            return null;
        }

        if (user.TwoFactorEnabled || !await signIn.CanSignInAsync(user)
            || await users.IsLockedOutAsync(user) || !await users.IsInRoleAsync(user, AdminIdentity.Role))
        {
            return null;
        }

        // The concurrency check and the replacement insert share one SaveChanges transaction.
        current.ConsumedAtUtc = DateTime.UtcNow;
        var response = AddPair(user, current.ExpiresAtUtc);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return response;
        }
        catch (DbUpdateConcurrencyException)
        {
            await RevokeReplayedSessionAsync(current);
            return null;
        }
    }

    private async Task RevokeReplayedSessionAsync(AdminRefreshToken token)
    {
        // Discard any failed rotation before updating the stamp. Never revoke a newer session.
        for (var attempt = 0; attempt < 3; attempt++)
        {
            db.ChangeTracker.Clear();
            var user = await users.FindByIdAsync(token.UserId);
            if (user?.SecurityStamp == null || token.SessionVersion != AdminTokens.SessionVersion(user))
            {
                return;
            }

            var result = await users.UpdateSecurityStampAsync(user);
            if (result.Succeeded)
            {
                return;
            }
            if (!result.Errors.Any(error => error.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
            {
                break;
            }
        }

        throw new InvalidOperationException("Failed to revoke admin sessions.");
    }

    private AdminTokens.TokenResponse AddPair(IdentityUser user, DateTime expiresAtUtc)
    {
        var value = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        db.RefreshTokens.Add(new AdminRefreshToken
        {
            TokenHash = Hash(value),
            UserId = user.Id,
            SessionVersion = AdminTokens.SessionVersion(user),
            ExpiresAtUtc = expiresAtUtc
        });
        return tokens.Issue(user, value, expiresAtUtc);
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}

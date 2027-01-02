using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DelArtHub.Web.Authorization;

internal sealed class AdminTokens(SymmetricSecurityKey key)
{
    public const string Issuer = "DelArtHub.Web";
    public const string Audience = "DelArtHub.Admin";
    private const int LifetimeSeconds = 3600;

    public TokenResponse Issue(IdentityUser user, string refreshToken, DateTime refreshExpiresAtUtc)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddSeconds(LifetimeSeconds);
        if (expiresAt > refreshExpiresAtUtc)
        {
            expiresAt = refreshExpiresAtUtc;
        }

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id,
                ["name"] = user.UserName!,
                ["role"] = AdminIdentity.Role,
                ["jti"] = Guid.NewGuid().ToString("N"),
                ["session"] = SessionVersion(user)
            }
        });

        return new TokenResponse(token, "Bearer", (int)(expiresAt - now).TotalSeconds,
            refreshToken, refreshExpiresAtUtc);
    }

    public static async Task ValidateAccountAsync(TokenValidatedContext context)
    {
        var users = context.HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
        var principal = context.Principal!;
        var id = principal.FindFirst("sub")?.Value;
        var user = id == null ? null : await users.FindByIdAsync(id);
        if (user?.SecurityStamp == null
            || user.TwoFactorEnabled
            || principal.FindFirst("session")?.Value != SessionVersion(user)
            || await users.IsLockedOutAsync(user)
            || !await users.IsInRoleAsync(user, AdminIdentity.Role))
        {
            context.Fail("Invalid admin session.");
        }
    }

    public static string SessionVersion(IdentityUser user) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(user.SecurityStamp!)));

    public sealed record TokenResponse(string AccessToken, string TokenType, int ExpiresIn,
        string RefreshToken, DateTime RefreshExpiresAtUtc);
}

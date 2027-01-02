using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace DelArtHub.Web.Authorization;

internal static class AdminAuthEndpoints
{
    public static void MapAdminAuth(this WebApplication app)
    {
        var auth = app.MapGroup("/api/admin/auth")
            .WithTags("AdminAuth")
            .RequireCors(AdminIdentity.Policy)
            .RequireAuthorization(AdminIdentity.Policy);

        auth.MapPost("/login", LoginAsync)
            .AllowAnonymous()
            .RequireRateLimiting("admin-login")
            .Produces<AdminTokens.TokenResponse>()
            .Produces(StatusCodes.Status401Unauthorized);
        auth.MapPost("/refresh", RefreshAsync)
            .AllowAnonymous()
            .RequireRateLimiting("admin-refresh")
            .Produces<AdminTokens.TokenResponse>()
            .Produces(StatusCodes.Status401Unauthorized);
        auth.MapGet("/me", (ClaimsPrincipal principal) => Results.Ok(new
        {
            id = principal.FindFirstValue("sub"),
            username = principal.Identity!.Name,
            role = principal.FindFirstValue("role")
        }));
        auth.MapPost("/logout", LogoutAsync);
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        UserManager<IdentityUser> users,
        SignInManager<IdentityUser> signIn,
        AdminSessions sessions,
        HttpResponse response,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return Results.BadRequest();
        }

        var user = await users.FindByNameAsync(request.Username);
        if (user == null || user.TwoFactorEnabled
            || !(await signIn.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true)).Succeeded
            || !await users.IsInRoleAsync(user, AdminIdentity.Role))
        {
            return Results.Unauthorized();
        }

        response.Headers.CacheControl = "no-store";
        return Results.Ok(await sessions.StartAsync(user, cancellationToken));
    }

    private static async Task<IResult> RefreshAsync(
        RefreshRequest request,
        AdminSessions sessions,
        HttpResponse response,
        CancellationToken cancellationToken)
    {
        response.Headers.CacheControl = "no-store";
        if (request.RefreshToken is not { Length: 43 })
        {
            return Results.Unauthorized();
        }

        var pair = await sessions.RefreshAsync(request.RefreshToken, cancellationToken);
        return pair == null ? Results.Unauthorized() : Results.Ok(pair);
    }

    private static async Task<IResult> LogoutAsync(ClaimsPrincipal principal, UserManager<IdentityUser> users)
    {
        var user = await users.FindByIdAsync(principal.FindFirstValue("sub")!);
        if (user == null)
        {
            return Results.Unauthorized();
        }

        var result = await users.UpdateSecurityStampAsync(user);
        return result.Succeeded ? Results.NoContent() : Results.Conflict();
    }

    private sealed record LoginRequest(string Username, string Password);
    private sealed record RefreshRequest(string RefreshToken);
}

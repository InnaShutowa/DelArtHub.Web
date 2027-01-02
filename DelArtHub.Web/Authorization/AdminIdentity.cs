using System.Security.Cryptography;
using DelArtHub.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DelArtHub.Web.Authorization;

public static class AdminIdentity
{
    public const string Policy = "Admin";
    public const string Role = "admin";

    public static void AddAdminIdentity(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var config = builder.Configuration;
        services.AddDbContext<AdminIdentityDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DelArtHub")));
        services.AddAuthentication();
        services.AddIdentityCore<IdentityUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AdminIdentityDbContext>()
            .AddSignInManager();
        services.AddScoped<AdminSeeder>();
    }

    public static bool AddAdminJwt(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var config = builder.Configuration;
        var development = builder.Environment.IsDevelopment();
        var origin = config["AdminAuth:Origin"] ?? (development ? "http://localhost:5174" : null);
        var secret = config["AdminAuth:SigningKey"];
        if (origin == null && secret == null)
        {
            return false;
        }

        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)
            || uri.GetLeftPart(UriPartial.Authority) != origin
            || !string.IsNullOrEmpty(uri.UserInfo)
            || (uri.Scheme != Uri.UriSchemeHttps && !(development && uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp)))
        {
            throw new InvalidOperationException("Set AdminAuth:Origin to the exact admin site origin.");
        }

        var bytes = secret == null && development
            ? RandomNumberGenerator.GetBytes(32)
            : Convert.FromBase64String(secret ?? string.Empty);
        if (bytes.Length < 32)
        {
            throw new InvalidOperationException("AdminAuth:SigningKey requires at least 32 random bytes in Base64.");
        }

        var key = new SymmetricSecurityKey(bytes);
        services.AddSingleton(new AdminTokens(key));
        services.AddScoped<AdminSessions>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true,
                ValidIssuer = AdminTokens.Issuer,
                ValidateAudience = true,
                ValidAudience = AdminTokens.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = "role",
                NameClaimType = "name"
            };
            options.Events = new JwtBearerEvents { OnTokenValidated = AdminTokens.ValidateAccountAsync };
        });
        services.AddAuthorizationBuilder().AddPolicy(Policy, policy =>
            policy.RequireAuthenticatedUser().RequireRole(Role));
        services.AddCors(options => options.AddPolicy(Policy, policy =>
            policy.WithOrigins(origin).AllowAnyMethod().WithHeaders("Authorization", "Content-Type")));
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter("admin-refresh", limiter =>
            {
                limiter.PermitLimit = 60;
                limiter.Window = TimeSpan.FromMinutes(1);
            });
            options.AddFixedWindowLimiter("admin-login", limiter =>
            {
                limiter.PermitLimit = 20;
                limiter.Window = TimeSpan.FromMinutes(1);
            });
        });
        return true;
    }
}

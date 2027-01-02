using DelArtHub.Data;
using Microsoft.AspNetCore.Identity;

namespace DelArtHub.Web.Authorization;

internal sealed class AdminSeeder(
    AdminIdentityDbContext db,
    UserManager<IdentityUser> users,
    RoleManager<IdentityRole> roles,
    IWebHostEnvironment environment,
    IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        const string name = "admin";
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = await users.FindByNameAsync(name);
        if (user != null)
        {
            if (!await users.IsInRoleAsync(user, name))
            {
                throw new InvalidOperationException("An account named admin already exists without the admin role.");
            }

            return;
        }

        user = new IdentityUser(name);
        var password = configuration["AdminAuth:SeedPassword"];
        EnsureSuccess(await users.CreateAsync(user, password
            ?? throw new InvalidOperationException("Set AdminAuth:SeedPassword before seeding.")));

        if (!await roles.RoleExistsAsync(name))
        {
            EnsureSuccess(await roles.CreateAsync(new IdentityRole(name)));
        }

        EnsureSuccess(await users.AddToRoleAsync(user, name));
        await transaction.CommitAsync();
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(error => error.Code)));
        }
    }
}

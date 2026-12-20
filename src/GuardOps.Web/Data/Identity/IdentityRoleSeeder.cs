
using GuardOps.Web.Models;
using GuardOps.Web.Security.Authorization;
using Microsoft.AspNetCore.Identity;

namespace GuardOps.Web.Data.Identity;

public static class IdentityRoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        // Ensure the platform administrator role exists.
        var roleName = GuardOpsRoles.PlatformAdministrator;

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole<Guid>(roleName));

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    roleResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Unable to create role '{roleName}': {errors}");
            }
        }

        // Read bootstrap credentials from environment variables.
        var email = Environment.GetEnvironmentVariable(
            "GUARDOPS_BOOTSTRAP_ADMIN_EMAIL");

        var password = Environment.GetEnvironmentVariable(
            "GUARDOPS_BOOTSTRAP_ADMIN_PASSWORD");

        // No bootstrap credentials: only seed the role.
        if (string.IsNullOrWhiteSpace(email) &&
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Both bootstrap administrator environment variables are required.");
        }

        email = email.Trim();

        // Never elevate an existing account through bootstrap.
        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "The bootstrap email already belongs to an account. " +
                "Bootstrap was stopped without changing that account's roles.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "Platform",
            LastName = "Administrator",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(
            user,
            password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                createResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Unable to create the platform administrator: {errors}");
        }

        var assignResult = await userManager.AddToRoleAsync(
            user,
            roleName);

        if (!assignResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                assignResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"Unable to assign the platform administrator role: {errors}");
        }
    }
}

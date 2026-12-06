using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Infrastructure.Contexts;
using ECommerceOrderManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerceOrderManagement.Infrastructure.DependencyInjection;

public static class IdentityDatabaseExtensions
{
    public static async Task ApplyIdentityMigrationsAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();

        await dbContext.Database.MigrateAsync();
    }

    public static async Task SeedAdminUserAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<IOptions<AdminUserOptions>>().Value;

        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentityDatabaseExtensions));

        if (string.IsNullOrWhiteSpace(options.Email) || string.IsNullOrWhiteSpace(options.Password))
        {
            logger.LogInformation("AdminUser configuration is empty. Admin user seeding was skipped.");
            return;
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        var normalizedEmail = options.Email.Trim().ToLowerInvariant();

        var user = await userManager.FindByEmailAsync(normalizedEmail);

        if (user is null)
        {
            user = ApplicationUser.Create(options.FirstName, options.LastName, normalizedEmail, timeProvider.GetUtcNow().UtcDateTime);

            var createResult = await userManager.CreateAsync(user, options.Password);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(error => error.Description));

                logger.LogError("Admin user {Email} could not be created: {Errors}", normalizedEmail, errors);
                return;
            }

            logger.LogInformation("Admin user {Email} was created.", normalizedEmail);
        }

        if (!await userManager.IsInRoleAsync(user, ApplicationRoles.Admin))
        {
            var addToRoleResult = await userManager.AddToRoleAsync(user, ApplicationRoles.Admin);

            if (!addToRoleResult.Succeeded)
            {
                var errors = string.Join(", ", addToRoleResult.Errors.Select(error => error.Description));
                logger.LogError("Admin user {Email} could not be added to role {Role}: {Errors}", normalizedEmail, ApplicationRoles.Admin, errors);
            }
            else
            {
                logger.LogInformation("Admin user {Email} was added to role {Role}.", normalizedEmail, ApplicationRoles.Admin);
            }
        }
    }
}
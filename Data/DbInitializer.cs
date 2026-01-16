using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VideoUpload.Models;

namespace VideoUpload.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ILogger? logger = null)
        {
            try
            {
                // Check if database can connect
                if (!await context.Database.CanConnectAsync())
                {
                    logger?.LogWarning("Cannot connect to database. Attempting to create...");
                    await context.Database.EnsureCreatedAsync();
                }

                // Apply pending migrations
                var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
                if (pendingMigrations.Any())
                {
                    logger?.LogInformation($"Applying {pendingMigrations.Count} pending migration(s)...");
                    await context.Database.MigrateAsync();
                    logger?.LogInformation("Migrations applied successfully.");
                }
                else
                {
                    logger?.LogInformation("No pending migrations.");
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Error during database migration.");
                throw; // Re-throw to be caught by Program.cs
            }

            // Create roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Create admin user
            if (await userManager.FindByEmailAsync("admin@videoupload.com") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@videoupload.com",
                    Email = "admin@videoupload.com",
                    DisplayName = "Administrator",
                    ChannelName = "Admin Channel",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.Now
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}

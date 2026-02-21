using ECommerce.Core.Constants;
using ECommerce.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
namespace ECommerce.Infrastructure.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<DbInitializer> logger)
        {
            try
            {
                if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
                {
                    await roleManager.CreateAsync(new IdentityRole(AppRoles.Admin));
                    await roleManager.CreateAsync(new IdentityRole(AppRoles.Customer));
                }

                var adminEmail = "admin@ecommerce.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    var user = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true,
                        FullName = "Admin User"
                    };

                    var result = await userManager.CreateAsync(user, "Admin123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, AppRoles.Admin);
                        logger.LogInformation("Admin user created successfully.");
                    }
                    else
                    {
                        logger.LogError("Error creating Admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}

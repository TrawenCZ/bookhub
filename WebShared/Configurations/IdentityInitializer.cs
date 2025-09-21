using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity;

namespace WebShared.Helpers;

public static class IdentityInitializer
{
    public static async Task CreateRoles(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in Constants.Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Create an initial superuser to manage admin users
        var configuration = serviceProvider.GetRequiredService<ConfigurationManager>();
        var userManager = serviceProvider.GetRequiredService<UserManager<LocalIdentityUser>>();

        var powerUserEmail = configuration.GetSection("PowerUserSettings")["Email"];
        var powerUserPassword = configuration.GetSection("PowerUserSettings")["Password"];

        if (powerUserEmail == null || powerUserPassword == null)
        {
            Console.WriteLine(
                "PowerUserSettings configuration section is missing values! Skipping power user initialization..."
            );
            return;
        }
        var powerUser = new LocalIdentityUser()
        {
            UserName = powerUserEmail,
            Email = powerUserEmail,
            User = new() { Username = powerUserEmail },
        };
        var existingPowerUser = await userManager.FindByEmailAsync(powerUser.Email);
        if (existingPowerUser == null)
        {
            var createPowerUser = await userManager.CreateAsync(powerUser, powerUserPassword);
            if (createPowerUser.Succeeded)
            {
                await userManager.AddToRoleAsync(powerUser, "Admin");
            }
        }
    }
}

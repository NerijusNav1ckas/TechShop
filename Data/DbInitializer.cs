using Microsoft.AspNetCore.Identity;

namespace TechShop.Data;

public class DbInitializer
{
    public static async Task Initialize(IServiceProvider services)
    {
        var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Admin", "Manager", "Customer" };

        foreach (string role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Nepavyko sukurti vaidmens: " + role);
                }
            }
        }
    }
}
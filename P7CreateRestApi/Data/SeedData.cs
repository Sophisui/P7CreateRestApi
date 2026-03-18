using Microsoft.AspNetCore.Identity;
using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles if they don't exist
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create admin user if it doesn't exist
            if (await userManager.FindByNameAsync("admin") == null)
            {
                var adminUser = new User
                {
                    UserName = "admin",
                    Email = "admin@p7.com",
                    Fullname = "Administrator",
                    Role = "Admin"
                };

                var result = await userManager.CreateAsync(adminUser, "Admin1234!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
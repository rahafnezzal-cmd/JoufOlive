using JoufOlive.Data;
using JoufOlive.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            string[] roles = { "Admin", "Vendor", "Customer" };

            foreach (var role in roles)
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));

            string[] vendorTypes = { "Farm", "Mill", "Producer" };

            foreach (var type in vendorTypes)
                if (!await context.VendorTypes.AnyAsync(t => t.Name == type))
                    context.VendorTypes.Add(new VendorType { Name = type });

            string[] categories =
            {
                "زيت زيتون",
                "زيتون",
                "صابون زيت الزيتون",
                "السمح",
                "حلوة الجوف",
                "تمور"
            };

            foreach (var category in categories)
                if (!await context.Categories.AnyAsync(c => c.Name == category))
                    context.Categories.Add(new Category { Name = category });

            await context.SaveChangesAsync();

            var adminEmail = "admin@joufolive.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Invoice.Domain.Entities;

namespace Invoice.Infrastructure.Identity
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "Manager", "SalesPerson" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create default admin
            var adminUser = await userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@ferozelectronics.com",
                    FirstName = "System",
                    LastName = "Administrator"
                };

                var createPowerUser = await userManager.CreateAsync(newAdmin, "Admin@123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
            
            // Create default manager
            var managerUser = await userManager.FindByNameAsync("manager");
            if (managerUser == null)
            {
                var newManager = new ApplicationUser
                {
                    UserName = "manager",
                    Email = "manager@ferozelectronics.com",
                    FirstName = "Branch",
                    LastName = "Manager"
                };

                var createManager = await userManager.CreateAsync(newManager, "Manager@123!");
                if (createManager.Succeeded)
                {
                    await userManager.AddToRoleAsync(newManager, "Manager");
                }
            }

            // Create default salesperson
            var salesUser = await userManager.FindByNameAsync("sales");
            if (salesUser == null)
            {
                var newSales = new ApplicationUser
                {
                    UserName = "sales",
                    Email = "sales@ferozelectronics.com",
                    FirstName = "Sales",
                    LastName = "Person"
                };

                var createSales = await userManager.CreateAsync(newSales, "Sales@123!");
                if (createSales.Succeeded)
                {
                    await userManager.AddToRoleAsync(newSales, "SalesPerson");
                }
            }
        }
    }
}

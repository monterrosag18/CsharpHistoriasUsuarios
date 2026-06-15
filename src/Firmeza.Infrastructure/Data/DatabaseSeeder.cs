using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Firmeza.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.OpenConnectionAsync();
        try
        {
            await context.Database.ExecuteSqlRawAsync("SELECT pg_advisory_lock(63831001);");
            await context.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { RoleNames.Administrator, RoleNames.Customer })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            const string adminEmail = "admin@firmeza.local";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Administrador Firmeza"
                };

                await userManager.CreateAsync(admin, "Admin123*");
                await userManager.AddToRoleAsync(admin, RoleNames.Administrator);
            }
            else if (!await userManager.IsInRoleAsync(admin, RoleNames.Administrator))
            {
                await userManager.AddToRoleAsync(admin, RoleNames.Administrator);
            }

            const string customerEmail = "cliente@firmeza.local";
            var customerUser = await userManager.FindByEmailAsync(customerEmail);
            if (customerUser is null)
            {
                customerUser = new ApplicationUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "3001234567",
                    FullName = "Cliente Demo"
                };

                await userManager.CreateAsync(customerUser, "Cliente123*");
                await userManager.AddToRoleAsync(customerUser, RoleNames.Customer);
            }
            else if (!await userManager.IsInRoleAsync(customerUser, RoleNames.Customer))
            {
                await userManager.AddToRoleAsync(customerUser, RoleNames.Customer);
            }

            if (!await context.Products.AnyAsync())
            {
                context.Products.AddRange(
                    new Product { Name = "Cemento gris 50kg", Category = "Cementos", Unit = "Bulto", Price = 31500, Stock = 120, Description = "Cemento de uso general para obra." },
                    new Product { Name = "Ladrillo bloque N4", Category = "Mamposteria", Unit = "Unidad", Price = 1800, Stock = 3000, Description = "Bloque estructural para muros." },
                    new Product { Name = "Arena lavada", Category = "Agregados", Unit = "m3", Price = 96000, Stock = 40, Description = "Arena limpia para mezclas." });
            }

            if (!await context.Customers.AnyAsync(c => c.Email == customerEmail || c.Document == "1000000001"))
            {
                context.Customers.Add(new Customer
                {
                    FullName = "Cliente Demo",
                    Document = "1000000001",
                    Email = "cliente@firmeza.local",
                    Phone = "3001234567",
                    Address = "Calle 10 # 20-30",
                    Age = 28
                });
            }

            await context.SaveChangesAsync();
        }
        finally
        {
            await context.Database.ExecuteSqlRawAsync("SELECT pg_advisory_unlock(63831001);");
            await context.Database.CloseConnectionAsync();
        }
    }
}

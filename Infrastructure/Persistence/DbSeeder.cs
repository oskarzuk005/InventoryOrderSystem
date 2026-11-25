using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Monitor Dell UltraSharp 27\" 4K",
                    Sku = "MON-DELL-27",
                    Price = 2199.00m,
                    StockQuantity = 15
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Klawiatura mechaniczna Keychron K2",
                    Sku = "KEY-K2-PRO",
                    Price = 449.00m,
                    StockQuantity = 30
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Stacja dokująca USB-C Thunderbolt",
                    Sku = "DOCK-TB4-01",
                    Price = 899.00m,
                    StockQuantity = 8
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync())
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@inventory.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin
            };

            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}
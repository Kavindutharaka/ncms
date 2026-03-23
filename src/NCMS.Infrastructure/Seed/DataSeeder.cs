using Microsoft.EntityFrameworkCore;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Infrastructure.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FullName = "System Admin",
                Role = "Admin",
                IsActive = true
            });
            await context.SaveChangesAsync();
        }

        if (!await context.ProductCategories.AnyAsync())
        {
            var categories = new[]
            {
                new ProductCategory { Name = "Beverages", Description = "Drinks and cocktails", SortOrder = 1 },
                new ProductCategory { Name = "Appetizers", Description = "Starters and snacks", SortOrder = 2 },
                new ProductCategory { Name = "Main Course", Description = "Main dishes", SortOrder = 3 },
                new ProductCategory { Name = "Desserts", Description = "Sweet treats", SortOrder = 4 },
                new ProductCategory { Name = "Spirits", Description = "Whiskey, Vodka, Rum etc.", SortOrder = 5 }
            };
            context.ProductCategories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.RestaurantTables.AnyAsync())
        {
            var tables = new List<RestaurantTable>();
            for (int i = 1; i <= 10; i++)
            {
                tables.Add(new RestaurantTable
                {
                    TableNumber = $"T{i}",
                    Capacity = i <= 6 ? 4 : 6,
                    LocationX = ((i - 1) % 5) * 2,
                    LocationY = ((i - 1) / 5) * 2,
                    Status = "Available"
                });
            }
            tables.Add(new RestaurantTable { TableNumber = "VIP-1", Capacity = 8, LocationX = 0, LocationY = 4, Status = "Available" });
            tables.Add(new RestaurantTable { TableNumber = "VIP-2", Capacity = 10, LocationX = 2, LocationY = 4, Status = "Available" });
            context.RestaurantTables.AddRange(tables);
            await context.SaveChangesAsync();
        }
    }
}

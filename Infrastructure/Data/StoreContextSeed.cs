using System.Text.Json;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class StoreContextSeed
{
    public static async Task SeedSync(StoreContext context)
    {   
        
        //if (context.Database.GetPendingMigrations().Any())
        //{
        //    await context.Database.MigrateAsync();
        //}

        if (!context.Product.Any())
        {
            var productsData = await File.ReadAllTextAsync("../Infrastructure/Data/SeedData/products.json");
            var products = JsonSerializer.Deserialize<List<Product>>(productsData);

            if (products == null) return;

            await context.Product.AddRangeAsync(products);

            await context.SaveChangesAsync();

        }   

    }
}

using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ProductRepository(StoreContext context) : IProductRepo
{
    public async void CreateProduct(Product product)
    {
        await context.Product.AddAsync(product);
    }
    public void DeleteProduct(Product product)
    {
        context.Product.Remove(product);
    }

    public async Task<Product?> GetProduct(int id)
    {
        return await context.Product.FindAsync(id);
    }

    public async Task<IReadOnlyList<Product>> GetProducts(string? brand, string? type, string? sort)
    {
        var query = context.Product.AsQueryable();

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(q => q.Brand == brand);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(q => q.Type == type);

        query = sort switch
        {
            "PriceAsc" => query.OrderBy(q=>q.Price),
            "PriceDesc" => query.OrderByDescending(q=>q.Price),
            _ => query.OrderBy(q=>q.Name)
        };

        return await query.ToListAsync();
    }
    public async Task<IReadOnlyList<string>> GetBrands()
    {
        return await context.Product.Select(x => x.Brand)
            .Distinct()
            .ToListAsync();   
    }
    public async Task<IReadOnlyList<string>> GetTypes()
    {
        return await context.Product.Select(p=>p.Type)
            .Distinct()
            .ToListAsync();
    }
    public void UpdateProduct(Product product)
    {

        context.Entry(product).State = EntityState.Modified;
        
        //return await context.Product
        //    .Where(p => p.Id == id)
        //    .ExecuteUpdateAsync(setter => setter
        //        .SetProperty(p => p.Name, product.Name)
        //        .SetProperty(p => p.Description, product.Description)
        //        .SetProperty(p => p.Price, product.Price)
        //        .SetProperty(p => p.Brand, product.Brand)
        //        .SetProperty(p => p.PictureUrl, product.PictureUrl)
        //        .SetProperty(p => p.Type, product.Type)
        //        .SetProperty(p => p.QuantityInStock, product.QuantityInStock)
        //    ) > 0;

    }

    public async Task<bool> SaveChangesAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }
}

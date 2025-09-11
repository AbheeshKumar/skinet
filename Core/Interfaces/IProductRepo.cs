
using Core.Entities;

namespace Core.Interfaces;

public interface IProductRepo
{
    Task<IReadOnlyList<Product>> GetProducts(string? brand, string? type, string? sort);
    Task<IReadOnlyList<string>> GetBrands();
    Task<IReadOnlyList<string>> GetTypes();
    Task<Product?> GetProduct(int id);
    void CreateProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(Product product);
    Task<bool> SaveChangesAsync();

}

using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(StoreContext context) : ControllerBase
{
    private readonly StoreContext context = context;
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await context.Product.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await context.Product.FindAsync(id);
        if (product == null) return NotFound();

        return product;
    }

    [HttpPost]
    public async Task<ActionResult<Product>> AddNewProduct(Product product)
    {
        await context.Product.AddAsync(product);
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Product>> UpdateProduct(int id, Product product)
    {
        var rows = await context.Product
            .Where(p => p.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(p=> p.Name, product.Name)
                .SetProperty(p=>p.Description, product.Description)
                .SetProperty(p=>p.Price, product.Price)
                .SetProperty(p=>p.Brand, product.Brand)
                .SetProperty(p=>p.PictureUrl, product.PictureUrl)
                .SetProperty(p=>p.Type, product.Type)
                .SetProperty(p=>p.QuantityInStock, product.QuantityInStock)
                );

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Product>> DeleteProduct(int id)
    {
        var product = await context.Product.FindAsync(id);
        if (product == null) return NotFound();

        context.Product.Remove(product);

        await context.SaveChangesAsync();
        return NoContent();
    }
    public async Task<bool> ProductExists(int id)
    {
        return await context.Product.AnyAsync(p => p.Id == id);
    }
}

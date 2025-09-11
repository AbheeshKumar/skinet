using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IGenericRepo<Product> repo) : ControllerBase
{
    
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts([FromQuery] string? brand, 
        [FromQuery] string? type, [FromQuery] string? sort)
    {
        var spec = new ProductSpecification(brand, type, sort);

        var products = await repo.ListAllAsync(spec);
        return Ok(products);
    }

    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
    {
        var spec = new TypeListSpecifications();

        return Ok(await repo.ListAllAsync(spec));
    }
    [HttpGet("brands")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
    {
        var spec = new BrandListSpecifications();

        return Ok(await repo.ListAllAsync(spec));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetProduct([FromRoute] int id)
    {
        Product? product = await repo.GetByIdAsync(id);
        if (product == null) return NotFound();

        return product;
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
    {
        repo.Add(product);

        if (await repo.SaveAllAsync())
        {
            //Provides Location Header
            return CreatedAtAction("GetProduct", new {id = product.Id}, product);
        }
        return BadRequest("Unable to create");
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Product>> UpdateProduct([FromRoute]int id, [FromBody] Product product)
    {
        if (id != product.Id) {
            return BadRequest("Id mismatch");
        }

        repo.Update(product);

        if (await repo.SaveAllAsync())
        {
            return NoContent();
        }
        return BadRequest("Can't Update Product");
        
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Product>> DeleteProduct([FromRoute] int id)
    {
        var product = await repo.GetByIdAsync(id);
        if (product == null) return NotFound();

        repo.Remove(product);

        if (await repo.SaveAllAsync()){
            return NoContent();
        }

        return BadRequest();
    }
}

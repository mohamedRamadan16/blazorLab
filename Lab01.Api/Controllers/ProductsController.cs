using Lab01.Api.Data;
using Lab01.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedDtos.DTOs;

namespace Lab01.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public ProductsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId
            })
            .FirstOrDefaultAsync();

        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductDto productDto)
    {
        var categoryExists = await _dbContext.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
        if (!categoryExists)
        {
            return BadRequest("Category does not exist.");
        }

        var product = new Product
        {
            Name = productDto.Name,
            Price = productDto.Price,
            ImageUrl = productDto.ImageUrl,
            CategoryId = productDto.CategoryId
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        productDto.Id = product.Id;

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, productDto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductDto productDto)
    {
        if (id != productDto.Id)
        {
            return BadRequest();
        }

        var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        var categoryExists = await _dbContext.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
        if (!categoryExists)
        {
            return BadRequest("Category does not exist.");
        }

        product.Name = productDto.Name;
        product.Price = productDto.Price;
        product.ImageUrl = productDto.ImageUrl;
        product.CategoryId = productDto.CategoryId;

        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}

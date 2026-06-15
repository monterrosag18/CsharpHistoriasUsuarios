using AutoMapper;
using AutoMapper.QueryableExtensions;
using Firmeza.Api.DTOs;
using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = RoleNames.Customer + "," + RoleNames.Administrator)]
public class ProductsController(ApplicationDbContext context, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(string? q, string? category)
    {
        var products = context.Products.Where(p => p.IsActive).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            products = products.Where(p => p.Name.Contains(q) || p.Category.Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(p => p.Category == category);
        }

        return await products.OrderBy(p => p.Name).ProjectTo<ProductDto>(mapper.ConfigurationProvider).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await context.Products.ProjectTo<ProductDto>(mapper.ConfigurationProvider).FirstOrDefaultAsync(p => p.Id == id);
        return product is null ? NotFound() : product;
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<ProductDto>> Create(ProductCreateDto dto)
    {
        var product = mapper.Map<Product>(dto);
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, mapper.Map<ProductDto>(product));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, ProductCreateDto dto)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        mapper.Map(dto, product);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        var hasSales = await context.SaleDetails.AnyAsync(d => d.ProductId == id);
        if (hasSales)
        {
            return Conflict("No se puede eliminar este producto porque aparece en ventas registradas.");
        }

        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return NoContent();
    }
}

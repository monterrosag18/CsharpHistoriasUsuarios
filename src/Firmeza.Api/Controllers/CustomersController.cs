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
[Route("api/customers")]
[Authorize(Policy = "AdminOnly")]
public class CustomersController(ApplicationDbContext context, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<List<CustomerDto>> GetAll(string? q)
    {
        var customers = context.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            customers = customers.Where(c => c.FullName.Contains(q) || c.Document.Contains(q));
        }

        return await customers.OrderBy(c => c.FullName).ProjectTo<CustomerDto>(mapper.ConfigurationProvider).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        var customer = await context.Customers.ProjectTo<CustomerDto>(mapper.ConfigurationProvider).FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : customer;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerCreateDto dto)
    {
        var customer = mapper.Map<Customer>(dto);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, mapper.Map<CustomerDto>(customer));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CustomerCreateDto dto)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        mapper.Map(dto, customer);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        var hasSales = await context.Sales.AnyAsync(s => s.CustomerId == id);
        if (hasSales)
        {
            return Conflict("No se puede eliminar este cliente porque ya tiene ventas registradas.");
        }

        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
        return NoContent();
    }
}

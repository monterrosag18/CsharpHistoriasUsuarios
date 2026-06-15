using System.Security.Claims;
using Firmeza.Api.DTOs;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize(Policy = "ClienteOnly")]
public class ProfileController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CustomerDto>> Get()
    {
        var customer = await GetCurrentCustomerAsync();
        if (customer is null)
        {
            return NotFound("No encontramos el perfil asociado a esta cuenta.");
        }

        return new CustomerDto(customer.Id, customer.FullName, customer.Document, customer.Email, customer.Phone, customer.Address, customer.Age);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CustomerUpdateDto dto)
    {
        var customer = await GetCurrentCustomerAsync();
        if (customer is null)
        {
            return NotFound("No encontramos el perfil asociado a esta cuenta.");
        }

        customer.FullName = dto.FullName;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;
        customer.Age = dto.Age;
        await context.SaveChangesAsync();

        return NoContent();
    }

    private Task<Firmeza.Domain.Entities.Customer?> GetCurrentCustomerAsync()
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirst("email")?.Value;
        return string.IsNullOrWhiteSpace(email)
            ? Task.FromResult<Firmeza.Domain.Entities.Customer?>(null)
            : context.Customers.FirstOrDefaultAsync(c => c.Email == email);
    }
}

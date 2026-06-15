using Firmeza.Api.DTOs;
using Firmeza.Api.Services;
using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext context,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterCustomerDto dto)
    {
        if (await userManager.FindByEmailAsync(dto.Email) is not null)
        {
            return Conflict("Ya existe un usuario con ese correo.");
        }
        if (await context.Customers.AnyAsync(c => c.Document == dto.Document))
        {
            return Conflict("Ya existe un cliente con ese documento.");
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = true,
            PhoneNumber = dto.Phone,
            FullName = dto.FullName
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        await userManager.AddToRoleAsync(user, RoleNames.Customer);
        var customer = new Customer
        {
            FullName = dto.FullName,
            Document = dto.Document,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            Age = dto.Age
        };
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        var token = await jwtTokenService.CreateTokenAsync(user);
        return new AuthResponseDto(token, user.FullName, user.Email!, customer.Id);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null)
        {
            return Unauthorized("Credenciales invalidas.");
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded)
        {
            return Unauthorized("Credenciales invalidas.");
        }

        if (!await userManager.IsInRoleAsync(user, RoleNames.Customer))
        {
            return Unauthorized("El token de cliente solo se emite para usuarios con rol Cliente.");
        }

        var customer = await context.Customers.FirstOrDefaultAsync(c => c.Email == user.Email);
        if (customer is null)
        {
            return BadRequest("La cuenta no tiene cliente asociado.");
        }

        var token = await jwtTokenService.CreateTokenAsync(user);
        return new AuthResponseDto(token, user.FullName, user.Email!, customer.Id);
    }
}

using System.ComponentModel.DataAnnotations;

namespace Firmeza.Api.DTOs;

public record RegisterCustomerDto(
    [Required] string FullName,
    [Required] string Document,
    [Required, EmailAddress] string Email,
    [Required] string Phone,
    string Address,
    [Range(0, 120)] int Age,
    [Required, MinLength(8)] string Password);

public record LoginDto([Required, EmailAddress] string Email, [Required] string Password);

public record AuthResponseDto(string Token, string FullName, string Email, int CustomerId);

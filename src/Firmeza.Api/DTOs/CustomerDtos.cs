using System.ComponentModel.DataAnnotations;

namespace Firmeza.Api.DTOs;

public record CustomerDto(int Id, string FullName, string Document, string Email, string Phone, string Address, int Age);

public record CustomerCreateDto(
    [Required] string FullName,
    [Required] string Document,
    [Required, EmailAddress] string Email,
    [Required] string Phone,
    string Address,
    [Range(0, 120)] int Age);

public record CustomerUpdateDto(
    [Required] string FullName,
    [Required] string Phone,
    string Address,
    [Range(0, 120)] int Age);

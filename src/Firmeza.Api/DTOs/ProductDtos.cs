using System.ComponentModel.DataAnnotations;

namespace Firmeza.Api.DTOs;

public record ProductDto(int Id, string Name, string Description, string Category, string Unit, decimal Price, int Stock, bool IsActive);

public record ProductCreateDto(
    [Required, StringLength(120)] string Name,
    [StringLength(500)] string Description,
    [Required, StringLength(80)] string Category,
    [Required, StringLength(30)] string Unit,
    [Range(0.01, 999999999)] decimal Price,
    [Range(0, 999999)] int Stock,
    bool IsActive);

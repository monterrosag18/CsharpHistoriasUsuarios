using System.ComponentModel.DataAnnotations;

namespace Firmeza.Admin.ViewModels;

public class ProductViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Unit { get; set; } = "Unidad";

    [Range(0.01, 999999999)]
    public decimal Price { get; set; }

    [Range(0, 999999)]
    public int Stock { get; set; }

    public bool IsActive { get; set; } = true;
}

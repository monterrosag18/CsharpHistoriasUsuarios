using System.ComponentModel.DataAnnotations;

namespace Firmeza.Domain.Entities;

public class Product
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Unit { get; set; } = "Unidad";

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}

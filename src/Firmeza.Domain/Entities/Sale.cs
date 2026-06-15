using Firmeza.Domain.Enums;

namespace Firmeza.Domain.Entities;

public class Sale
{
    public int Id { get; set; }

    public string Number { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Tax { get; set; }

    public decimal Total { get; set; }

    public SaleStatus Status { get; set; } = SaleStatus.Completed;

    public string? ReceiptPath { get; set; }

    public ICollection<SaleDetail> Details { get; set; } = new List<SaleDetail>();
}

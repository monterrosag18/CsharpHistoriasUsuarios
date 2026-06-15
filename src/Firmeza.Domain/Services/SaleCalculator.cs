using Firmeza.Domain.Entities;

namespace Firmeza.Domain.Services;

public static class SaleCalculator
{
    public const decimal DefaultTaxRate = 0.19m;

    public static void Recalculate(Sale sale, decimal taxRate = DefaultTaxRate)
    {
        foreach (var detail in sale.Details)
        {
            detail.LineTotal = detail.Quantity * detail.UnitPrice;
        }

        sale.Subtotal = sale.Details.Sum(detail => detail.LineTotal);
        sale.Tax = Math.Round(sale.Subtotal * taxRate, 2);
        sale.Total = sale.Subtotal + sale.Tax;
    }
}

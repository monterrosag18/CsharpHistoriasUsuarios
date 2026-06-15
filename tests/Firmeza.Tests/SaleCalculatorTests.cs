using Firmeza.Domain.Entities;
using Firmeza.Domain.Services;
using Xunit;

namespace Firmeza.Tests;

public class SaleCalculatorTests
{
    [Fact]
    public void Recalculate_ComputesSubtotalTaxAndTotal()
    {
        var sale = new Sale
        {
            Details =
            [
                new SaleDetail { Quantity = 2, UnitPrice = 10000 },
                new SaleDetail { Quantity = 1, UnitPrice = 5000 }
            ]
        };

        SaleCalculator.Recalculate(sale);

        Assert.Equal(25000, sale.Subtotal);
        Assert.Equal(4750, sale.Tax);
        Assert.Equal(29750, sale.Total);
    }
}

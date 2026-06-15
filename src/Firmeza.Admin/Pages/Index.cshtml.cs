using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalSales { get; set; }
    public decimal TotalRevenue { get; set; }

    public async Task OnGetAsync()
    {
        TotalProducts = await context.Products.CountAsync();
        TotalCustomers = await context.Customers.CountAsync();
        TotalSales = await context.Sales.CountAsync();
        TotalRevenue = await context.Sales.SumAsync(s => (decimal?)s.Total) ?? 0;
    }
}

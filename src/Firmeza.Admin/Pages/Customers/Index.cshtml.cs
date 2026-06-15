using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages.Customers;

public class IndexModel(ApplicationDbContext context, IExportService exportService) : PageModel
{
    public List<Customer> Customers { get; set; } = [];
    public string? Query { get; set; }

    public async Task OnGetAsync(string? q)
    {
        Query = q;
        var customers = context.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            customers = customers.Where(c => c.FullName.Contains(q) || c.Document.Contains(q));
        }
        Customers = await customers.OrderBy(c => c.FullName).ToListAsync();
    }

    public async Task<FileContentResult> OnGetExportAsync()
    {
        var customers = await context.Customers.OrderBy(c => c.FullName).ToListAsync();
        var file = exportService.CustomersToExcel(customers);
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "clientes-firmeza.xlsx");
    }
}

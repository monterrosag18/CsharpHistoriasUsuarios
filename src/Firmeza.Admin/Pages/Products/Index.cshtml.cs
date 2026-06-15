using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages.Products;

public class IndexModel(ApplicationDbContext context, IExportService exportService) : PageModel
{
    public List<Product> Products { get; set; } = [];
    public List<string> Categories { get; set; } = [];
    public string? Query { get; set; }
    public string? Category { get; set; }

    public async Task OnGetAsync(string? q, string? category)
    {
        Query = q;
        Category = category;
        Categories = await context.Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();
        var products = context.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            products = products.Where(p => p.Name.Contains(q) || p.Category.Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(p => p.Category == category);
        }
        Products = await products.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<FileContentResult> OnGetExportAsync()
    {
        var products = await context.Products.OrderBy(p => p.Name).ToListAsync();
        var file = exportService.ProductsToExcel(products);
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "productos-firmeza.xlsx");
    }
}

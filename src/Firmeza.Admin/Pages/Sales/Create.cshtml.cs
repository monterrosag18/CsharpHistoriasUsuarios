using System.ComponentModel.DataAnnotations;
using Firmeza.Domain.Entities;
using Firmeza.Domain.Services;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages.Sales;

public class CreateModel(ApplicationDbContext context, IWebHostEnvironment environment, IReceiptPdfService receiptPdfService) : PageModel
{
    [BindProperty, Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [BindProperty, Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [BindProperty, Range(1, 9999)]
    public int Quantity { get; set; } = 1;

    public SelectList Customers { get; set; } = default!;
    public SelectList Products { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadListsAsync();
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var customer = await context.Customers.FindAsync(CustomerId);
        var product = await context.Products.FindAsync(ProductId);
        if (customer is null || product is null)
        {
            ModelState.AddModelError(string.Empty, "Cliente o producto no encontrado.");
            return Page();
        }
        if (product.Stock < Quantity)
        {
            ModelState.AddModelError(nameof(Quantity), "No hay stock suficiente para esta venta.");
            return Page();
        }

        var sale = new Sale
        {
            Number = $"V-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Customer = customer,
            Details =
            [
                new SaleDetail
                {
                    Product = product,
                    Quantity = Quantity,
                    UnitPrice = product.Price
                }
            ]
        };
        SaleCalculator.Recalculate(sale);
        product.Stock -= Quantity;
        context.Sales.Add(sale);
        await context.SaveChangesAsync();

        var receiptsRoot = Path.Combine(environment.WebRootPath, "recibos");
        sale.ReceiptPath = receiptPdfService.Generate(sale, receiptsRoot);
        await context.SaveChangesAsync();

        TempData["Message"] = "Venta registrada y recibo PDF generado.";
        return RedirectToPage("/Sales/Index");
    }

    private async Task LoadListsAsync()
    {
        Customers = new SelectList(await context.Customers.OrderBy(c => c.FullName).ToListAsync(), "Id", "FullName");
        Products = new SelectList(await context.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
    }
}

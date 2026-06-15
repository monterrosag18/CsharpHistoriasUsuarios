using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages.Products;

public class DeleteModel(ApplicationDbContext context) : PageModel
{
    public Product? Product { get; set; }

    [BindProperty]
    public int ProductId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Product = await context.Products.FindAsync(id);
        if (Product is null)
        {
            return NotFound();
        }
        ProductId = id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var product = await context.Products.FindAsync(ProductId);
        if (product is not null)
        {
            var hasSales = await context.SaleDetails.AnyAsync(d => d.ProductId == ProductId);
            if (hasSales)
            {
                TempData["Message"] = "No se puede eliminar este producto porque aparece en ventas registradas. Puedes editarlo o marcarlo como inactivo.";
                return RedirectToPage("/Products/Index");
            }

            context.Products.Remove(product);
            await context.SaveChangesAsync();
        }
        TempData["Message"] = "Producto eliminado.";
        return RedirectToPage("/Products/Index");
    }
}

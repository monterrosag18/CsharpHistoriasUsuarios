using Firmeza.Admin.ViewModels;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Products;

public class EditModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public ProductViewModel Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        Input = new ProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Category = product.Category,
            Unit = product.Unit,
            Price = product.Price,
            Stock = product.Stock,
            IsActive = product.IsActive
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var product = await context.Products.FindAsync(Input.Id);
        if (product is null)
        {
            return NotFound();
        }

        product.Name = Input.Name;
        product.Description = Input.Description;
        product.Category = Input.Category;
        product.Unit = Input.Unit;
        product.Price = Input.Price;
        product.Stock = Input.Stock;
        product.IsActive = Input.IsActive;
        await context.SaveChangesAsync();
        TempData["Message"] = "Producto actualizado correctamente.";
        return RedirectToPage("/Products/Index");
    }
}

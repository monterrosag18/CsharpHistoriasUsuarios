using Firmeza.Admin.ViewModels;
using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Products;

public class CreateModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public ProductViewModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        context.Products.Add(new Product
        {
            Name = Input.Name,
            Description = Input.Description,
            Category = Input.Category,
            Unit = Input.Unit,
            Price = Input.Price,
            Stock = Input.Stock,
            IsActive = Input.IsActive
        });
        await context.SaveChangesAsync();
        TempData["Message"] = "Producto creado correctamente.";
        return RedirectToPage("/Products/Index");
    }
}

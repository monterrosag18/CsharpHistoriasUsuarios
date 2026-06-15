using Firmeza.Admin.ViewModels;
using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Customers;

public class CreateModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public CustomerViewModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var age = ParseAgeOrAddError();
        if (!ModelState.IsValid)
        {
            return Page();
        }

        context.Customers.Add(new Customer
        {
            FullName = Input.FullName,
            Document = Input.Document,
            Email = Input.Email,
            Phone = Input.Phone,
            Address = Input.Address,
            Age = age
        });
        await context.SaveChangesAsync();
        TempData["Message"] = "Cliente creado correctamente.";
        return RedirectToPage("/Customers/Index");
    }

    private int ParseAgeOrAddError()
    {
        try
        {
            return int.Parse(Input.AgeText);
        }
        catch (Exception)
        {
            ModelState.AddModelError("Input.AgeText", "La edad debe ser un numero entero valido.");
            return 0;
        }
    }
}

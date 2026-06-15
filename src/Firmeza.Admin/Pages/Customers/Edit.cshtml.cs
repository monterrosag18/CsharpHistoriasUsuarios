using Firmeza.Admin.ViewModels;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Customers;

public class EditModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public CustomerViewModel Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        Input = new CustomerViewModel
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Document = customer.Document,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address,
            AgeText = customer.Age.ToString()
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var age = ParseAgeOrAddError();
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var customer = await context.Customers.FindAsync(Input.Id);
        if (customer is null)
        {
            return NotFound();
        }

        customer.FullName = Input.FullName;
        customer.Document = Input.Document;
        customer.Email = Input.Email;
        customer.Phone = Input.Phone;
        customer.Address = Input.Address;
        customer.Age = age;
        await context.SaveChangesAsync();
        TempData["Message"] = "Cliente actualizado correctamente.";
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

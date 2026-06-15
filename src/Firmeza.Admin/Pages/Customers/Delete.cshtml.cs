using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages.Customers;

public class DeleteModel(ApplicationDbContext context) : PageModel
{
    public Customer? Customer { get; set; }

    [BindProperty]
    public int CustomerId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Customer = await context.Customers.FindAsync(id);
        if (Customer is null)
        {
            return NotFound();
        }
        CustomerId = id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var customer = await context.Customers.FindAsync(CustomerId);
        if (customer is not null)
        {
            var hasSales = await context.Sales.AnyAsync(s => s.CustomerId == CustomerId);
            if (hasSales)
            {
                TempData["Message"] = "No se puede eliminar este cliente porque ya tiene ventas registradas. Conserva el historial o edita sus datos.";
                return RedirectToPage("/Customers/Index");
            }

            context.Customers.Remove(customer);
            await context.SaveChangesAsync();
        }
        TempData["Message"] = "Cliente eliminado.";
        return RedirectToPage("/Customers/Index");
    }
}

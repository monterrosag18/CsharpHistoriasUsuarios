using System.ComponentModel.DataAnnotations;
using Firmeza.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Imports;

public class IndexModel(IExcelImportService importService) : PageModel
{
    [BindProperty, Required]
    public IFormFile? Upload { get; set; }

    public ImportResult? Result { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Upload is null || Upload.Length == 0)
        {
            ModelState.AddModelError(nameof(Upload), "Selecciona un archivo .xlsx valido.");
            return Page();
        }

        await using var stream = Upload.OpenReadStream();
        Result = await importService.ImportDenormalizedAsync(stream, Upload.FileName);
        return Page();
    }
}

using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Admin.Pages.Sales;

public class IndexModel(
    ApplicationDbContext context,
    IExportService exportService,
    IReceiptPdfService receiptPdfService,
    IWebHostEnvironment environment,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : PageModel
{
    public List<Sale> Sales { get; set; } = [];

    public async Task OnGetAsync()
    {
        Sales = await context.Sales.Include(s => s.Customer).OrderByDescending(s => s.Date).ToListAsync();
    }

    public async Task<FileContentResult> OnGetExportPdfAsync()
    {
        var sales = await context.Sales.Include(s => s.Customer).OrderByDescending(s => s.Date).ToListAsync();
        var file = exportService.SalesToPdf(sales);
        return File(file, "application/pdf", "ventas-firmeza.pdf");
    }

    public async Task<IActionResult> OnGetReceiptAsync(int id)
    {
        var sale = await context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Details)
            .ThenInclude(detail => detail.Product)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale is null)
        {
            TempData["Message"] = "No se encontro la venta seleccionada.";
            return RedirectToPage("/Sales/Index");
        }

        if (string.IsNullOrWhiteSpace(sale.ReceiptPath))
        {
            var receiptsRoot = Path.Combine(environment.WebRootPath, "recibos");
            sale.ReceiptPath = receiptPdfService.Generate(sale, receiptsRoot);
            await context.SaveChangesAsync();
        }
        else
        {
            try
            {
                var receiptsRoot = Path.Combine(environment.WebRootPath, "recibos");
                receiptPdfService.Generate(sale, receiptsRoot);
            }
            catch
            {
                // Si no puede regenerarse localmente, se intenta descargar desde la API.
            }
        }

        var receiptFileName = Path.GetFileName(sale.ReceiptPath);
        var localPath = Path.Combine(environment.WebRootPath, "recibos", receiptFileName);
        if (System.IO.File.Exists(localPath))
        {
            return PhysicalFile(localPath, "application/pdf", $"recibo-{sale.Number}.pdf");
        }

        var configuredApiUrl = configuration["PublicApiUrl"]?.TrimEnd('/');
        var candidateApiUrls = new[] { configuredApiUrl, "http://api:8080", "http://localhost:5080" }
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Distinct();

        foreach (var apiUrl in candidateApiUrls)
        {
            try
            {
                var client = httpClientFactory.CreateClient();
                var bytes = await client.GetByteArrayAsync($"{apiUrl}{sale.ReceiptPath}");
                return File(bytes, "application/pdf", $"recibo-{sale.Number}.pdf");
            }
            catch
            {
                // Intenta el siguiente origen configurado.
            }
        }

        TempData["Message"] = "No se encontro el archivo del recibo. Regenera la venta o verifica el servicio de API.";
        return RedirectToPage("/Sales/Index");
    }
}

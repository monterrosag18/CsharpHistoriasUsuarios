using AutoMapper;
using AutoMapper.QueryableExtensions;
using Firmeza.Api.DTOs;
using Firmeza.Domain.Entities;
using Firmeza.Domain.Services;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Firmeza.Api.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize(Roles = RoleNames.Customer + "," + RoleNames.Administrator)]
public class SalesController(
    ApplicationDbContext context,
    IMapper mapper,
    IWebHostEnvironment environment,
    IReceiptPdfService receiptPdfService,
    IEmailSender emailSender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<List<SaleDto>> GetAll()
    {
        return await context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Details).ThenInclude(d => d.Product)
            .OrderByDescending(s => s.Date)
            .ProjectTo<SaleDto>(mapper.ConfigurationProvider)
            .ToListAsync();
    }

    [HttpPost]
    [Authorize(Policy = "ClienteOnly")]
    public async Task<ActionResult<SaleDto>> Create(SaleCreateDto dto)
    {
        var customer = await GetCurrentCustomerAsync();
        if (customer is null)
        {
            return BadRequest("Cliente no encontrado.");
        }

        var productIds = dto.Items.Select(i => i.ProductId).ToList();
        var products = await context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
        var sale = new Sale
        {
            Number = $"V-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Customer = customer
        };

        foreach (var item in dto.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product is null)
            {
                return BadRequest($"Producto {item.ProductId} no encontrado.");
            }
            if (product.Stock < item.Quantity)
            {
                return BadRequest($"Stock insuficiente para {product.Name}.");
            }

            product.Stock -= item.Quantity;
            sale.Details.Add(new SaleDetail
            {
                Product = product,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        SaleCalculator.Recalculate(sale);
        context.Sales.Add(sale);
        await context.SaveChangesAsync();

        var webRoot = environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
        var receiptsRoot = Path.Combine(webRoot, "recibos");
        sale.ReceiptPath = receiptPdfService.Generate(sale, receiptsRoot);
        await context.SaveChangesAsync();

        try
        {
            var physicalReceipt = Path.Combine(webRoot, sale.ReceiptPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            await emailSender.SendAsync(customer.Email, "Comprobante de compra Firmeza", $"<p>Hola {customer.FullName}, adjuntamos tu comprobante de compra.</p>", physicalReceipt);
        }
        catch
        {
            // La compra no se revierte si el SMTP externo falla; queda el recibo para descarga.
        }

        var saved = await context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Details).ThenInclude(d => d.Product)
            .FirstAsync(s => s.Id == sale.Id);
        return mapper.Map<SaleDto>(saved);
    }

    [HttpGet("my")]
    [Authorize(Policy = "ClienteOnly")]
    public async Task<ActionResult<List<SaleDto>>> GetMySales()
    {
        var customer = await GetCurrentCustomerAsync();
        if (customer is null)
        {
            return BadRequest("Cliente no encontrado.");
        }

        return await context.Sales
            .Where(s => s.CustomerId == customer.Id)
            .Include(s => s.Customer)
            .Include(s => s.Details).ThenInclude(d => d.Product)
            .OrderByDescending(s => s.Date)
            .ProjectTo<SaleDto>(mapper.ConfigurationProvider)
            .ToListAsync();
    }

    [HttpGet("{id:int}/receipt")]
    public async Task<IActionResult> DownloadReceipt(int id)
    {
        var sale = await context.Sales.FindAsync(id);
        if (sale?.ReceiptPath is null)
        {
            return NotFound();
        }

        var webRoot = environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
        var path = Path.Combine(webRoot, sale.ReceiptPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        return PhysicalFile(path, "application/pdf", $"recibo-{sale.Number}.pdf");
    }

    private Task<Customer?> GetCurrentCustomerAsync()
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirst("email")?.Value;
        return string.IsNullOrWhiteSpace(email)
            ? Task.FromResult<Customer?>(null)
            : context.Customers.FirstOrDefaultAsync(c => c.Email == email);
    }
}

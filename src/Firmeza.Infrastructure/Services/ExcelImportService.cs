using Firmeza.Domain.Entities;
using Firmeza.Domain.Services;
using Firmeza.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Firmeza.Infrastructure.Services;

public record ImportResult(int ProductsProcessed, int CustomersProcessed, int SalesProcessed, List<string> Errors);

public interface IExcelImportService
{
    Task<ImportResult> ImportDenormalizedAsync(Stream file, string fileName, CancellationToken cancellationToken = default);
}

public class ExcelImportService(ApplicationDbContext context) : IExcelImportService
{
    public async Task<ImportResult> ImportDenormalizedAsync(Stream file, string fileName, CancellationToken cancellationToken = default)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage(file);
        var worksheet = package.Workbook.Worksheets.FirstOrDefault();
        if (worksheet is null || worksheet.Dimension is null)
        {
            return new ImportResult(0, 0, 0, ["El archivo Excel no contiene datos."]);
        }

        var headers = ReadHeaders(worksheet);
        var products = 0;
        var customers = 0;
        var sales = 0;
        var errors = new List<string>();

        for (var row = 2; row <= worksheet.Dimension.End.Row; row++)
        {
            try
            {
                var productName = GetValue(worksheet, headers, row, "producto", "product", "nombre_producto");
                var customerDocument = GetValue(worksheet, headers, row, "documento", "cedula", "cliente_documento");
                var customerName = GetValue(worksheet, headers, row, "cliente", "customer", "nombre_cliente");
                var quantityText = GetValue(worksheet, headers, row, "cantidad", "quantity");
                var priceText = GetValue(worksheet, headers, row, "precio", "price");

                if (string.IsNullOrWhiteSpace(productName) && string.IsNullOrWhiteSpace(customerName))
                {
                    continue;
                }

                Product? product = null;
                if (!string.IsNullOrWhiteSpace(productName))
                {
                    var price = ParseDecimal(priceText, "precio", row);
                    product = await context.Products.FirstOrDefaultAsync(p => p.Name == productName, cancellationToken);
                    if (product is null)
                    {
                        product = new Product
                        {
                            Name = productName,
                            Category = GetValue(worksheet, headers, row, "categoria", "category") ?? "General",
                            Unit = GetValue(worksheet, headers, row, "unidad", "unit") ?? "Unidad",
                            Price = price,
                            Stock = ParseInt(GetValue(worksheet, headers, row, "stock"), "stock", row, allowEmpty: true)
                        };
                        context.Products.Add(product);
                    }
                    else
                    {
                        product.Price = price;
                        product.Stock += ParseInt(GetValue(worksheet, headers, row, "stock"), "stock", row, allowEmpty: true);
                    }
                    products++;
                }

                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(customerName) && !string.IsNullOrWhiteSpace(customerDocument))
                {
                    customer = await context.Customers.FirstOrDefaultAsync(c => c.Document == customerDocument, cancellationToken);
                    if (customer is null)
                    {
                        customer = new Customer
                        {
                            FullName = customerName,
                            Document = customerDocument,
                            Email = GetValue(worksheet, headers, row, "correo", "email") ?? string.Empty,
                            Phone = GetValue(worksheet, headers, row, "telefono", "phone") ?? string.Empty,
                            Address = GetValue(worksheet, headers, row, "direccion", "address") ?? string.Empty,
                            Age = ParseInt(GetValue(worksheet, headers, row, "edad", "age"), "edad", row, allowEmpty: true)
                        };
                        context.Customers.Add(customer);
                    }
                    customers++;
                }

                if (product is not null && customer is not null && !string.IsNullOrWhiteSpace(quantityText))
                {
                    var quantity = ParseInt(quantityText, "cantidad", row);
                    var sale = new Sale
                    {
                        Number = $"V-{DateTime.UtcNow:yyyyMMddHHmmss}-{row}",
                        Customer = customer,
                        Details =
                        [
                            new SaleDetail
                            {
                                Product = product,
                                Quantity = quantity,
                                UnitPrice = product.Price
                            }
                        ]
                    };
                    SaleCalculator.Recalculate(sale);
                    context.Sales.Add(sale);
                    sales++;
                }
            }
            catch (Exception ex)
            {
                var message = $"Fila {row}: {ex.Message}";
                errors.Add(message);
                context.ImportLogs.Add(new ImportLog
                {
                    FileName = fileName,
                    RowNumber = row,
                    Level = "Error",
                    Message = message
                });
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        return new ImportResult(products, customers, sales, errors);
    }

    private static Dictionary<string, int> ReadHeaders(ExcelWorksheet worksheet)
    {
        var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var column = 1; column <= worksheet.Dimension.End.Column; column++)
        {
            var header = worksheet.Cells[1, column].Text.Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(header))
            {
                headers[header] = column;
            }
        }
        return headers;
    }

    private static string? GetValue(ExcelWorksheet worksheet, Dictionary<string, int> headers, int row, params string[] aliases)
    {
        foreach (var alias in aliases)
        {
            if (headers.TryGetValue(alias, out var column))
            {
                var value = worksheet.Cells[row, column].Text.Trim();
                return string.IsNullOrWhiteSpace(value) ? null : value;
            }
        }
        return null;
    }

    private static decimal ParseDecimal(string? value, string field, int row)
    {
        if (decimal.TryParse(value, out var parsed) && parsed >= 0)
        {
            return parsed;
        }
        throw new InvalidOperationException($"El campo {field} de la fila {row} debe ser un numero decimal valido.");
    }

    private static int ParseInt(string? value, string field, int row, bool allowEmpty = false)
    {
        if (allowEmpty && string.IsNullOrWhiteSpace(value))
        {
            return 0;
        }

        if (int.TryParse(value, out var parsed) && parsed >= 0)
        {
            return parsed;
        }

        throw new InvalidOperationException($"El campo {field} de la fila {row} debe ser un numero entero valido.");
    }
}

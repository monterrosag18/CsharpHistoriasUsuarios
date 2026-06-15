using Firmeza.Domain.Entities;
using System.Globalization;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Firmeza.Infrastructure.Services;

public interface IExportService
{
    byte[] ProductsToExcel(IEnumerable<Product> products);
    byte[] CustomersToExcel(IEnumerable<Customer> customers);
    byte[] SalesToPdf(IEnumerable<Sale> sales);
}

public class ExportService : IExportService
{
    private static readonly CultureInfo ColombianCulture = CultureInfo.GetCultureInfo("es-CO");

    public byte[] ProductsToExcel(IEnumerable<Product> products)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Productos");
        sheet.Cells["A1:E1"].LoadFromArrays(new[] { new object[] { "Nombre", "Categoria", "Unidad", "Precio", "Stock" } });
        var row = 2;
        foreach (var product in products)
        {
            sheet.Cells[row, 1].Value = product.Name;
            sheet.Cells[row, 2].Value = product.Category;
            sheet.Cells[row, 3].Value = product.Unit;
            sheet.Cells[row, 4].Value = product.Price;
            sheet.Cells[row, 5].Value = product.Stock;
            row++;
        }
        sheet.Cells.AutoFitColumns();
        return package.GetAsByteArray();
    }

    public byte[] CustomersToExcel(IEnumerable<Customer> customers)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Clientes");
        sheet.Cells["A1:F1"].LoadFromArrays(new[] { new object[] { "Nombre", "Documento", "Correo", "Telefono", "Direccion", "Edad" } });
        var row = 2;
        foreach (var customer in customers)
        {
            sheet.Cells[row, 1].Value = customer.FullName;
            sheet.Cells[row, 2].Value = customer.Document;
            sheet.Cells[row, 3].Value = customer.Email;
            sheet.Cells[row, 4].Value = customer.Phone;
            sheet.Cells[row, 5].Value = customer.Address;
            sheet.Cells[row, 6].Value = customer.Age;
            row++;
        }
        sheet.Cells.AutoFitColumns();
        return package.GetAsByteArray();
    }

    public byte[] SalesToPdf(IEnumerable<Sale> sales)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Header().Text("Reporte de ventas Firmeza").FontSize(20).Bold();
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });
                    table.Header(header =>
                    {
                        header.Cell().Text("Numero").Bold();
                        header.Cell().Text("Cliente").Bold();
                        header.Cell().Text("Fecha").Bold();
                        header.Cell().AlignRight().Text("Total").Bold();
                    });
                    foreach (var sale in sales)
                    {
                        table.Cell().Text(sale.Number);
                        table.Cell().Text(sale.Customer?.FullName ?? "");
                        table.Cell().Text(sale.Date.ToString("yyyy-MM-dd"));
                        table.Cell().AlignRight().Text(Money(sale.Total));
                    }
                });
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Generado por Firmeza");
                    text.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }

    private static string Money(decimal amount) => $"COP {amount.ToString("N0", ColombianCulture)}";
}

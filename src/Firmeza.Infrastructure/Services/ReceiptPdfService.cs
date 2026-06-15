using Firmeza.Domain.Entities;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Firmeza.Infrastructure.Services;

public interface IReceiptPdfService
{
    string Generate(Sale sale, string receiptsRoot);
}

public class ReceiptPdfService : IReceiptPdfService
{
    private static readonly CultureInfo ColombianCulture = CultureInfo.GetCultureInfo("es-CO");

    public string Generate(Sale sale, string receiptsRoot)
    {
        Directory.CreateDirectory(receiptsRoot);
        QuestPDF.Settings.License = LicenseType.Community;

        var fileName = $"recibo-{sale.Number}.pdf";
        var path = Path.Combine(receiptsRoot, fileName);

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(35);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(text => text.FontSize(10));
                page.Header().Column(column =>
                {
                    column.Item().Text("Firmeza").FontSize(24).Bold().FontColor(Colors.Blue.Darken3);
                    column.Item().Text($"Recibo de venta {sale.Number}");
                    column.Item().Text($"Fecha: {sale.Date:yyyy-MM-dd HH:mm}");
                });
                page.Content().PaddingVertical(20).Column(column =>
                {
                    column.Item().Text($"Cliente: {sale.Customer?.FullName}");
                    column.Item().Text($"Documento: {sale.Customer?.Document}");
                    column.Item().Text($"Correo: {sale.Customer?.Email}");
                    column.Item().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(90);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Producto").Bold();
                            header.Cell().AlignRight().Text("Cantidad").Bold();
                            header.Cell().AlignRight().Text("Precio").Bold();
                            header.Cell().AlignRight().Text("Total").Bold();
                        });
                        foreach (var detail in sale.Details)
                        {
                            table.Cell().Text(detail.Product?.Name ?? "Producto");
                            table.Cell().AlignRight().Text(detail.Quantity.ToString());
                            table.Cell().AlignRight().Text(Money(detail.UnitPrice));
                            table.Cell().AlignRight().Text(Money(detail.LineTotal));
                        }
                    });
                    column.Item().PaddingTop(15).AlignRight().Column(totals =>
                    {
                        totals.Item().Text($"Subtotal: {Money(sale.Subtotal)}");
                        totals.Item().Text($"IVA: {Money(sale.Tax)}");
                        totals.Item().Text($"Total: {Money(sale.Total)}").FontSize(14).Bold();
                    });
                });
                page.Footer().AlignCenter().Text("Gracias por comprar en Firmeza.");
            });
        }).GeneratePdf(path);

        return $"/recibos/{fileName}";
    }

    private static string Money(decimal amount) => $"COP {amount.ToString("N0", ColombianCulture)}";
}

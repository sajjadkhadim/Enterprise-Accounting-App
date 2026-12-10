using Accounting.FixedAssets.Application.Maintenance.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class MaintenanceVendorInvoicePdfGenerator
{
    public byte[] Generate(MaintenanceVendorInvoiceDto invoice)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("MAINTENANCE VENDOR INVOICE")
                            .FontSize(20)
                            .Bold();

                        column.Item()
                            .Text($"Invoice: {invoice.InvoiceNumber}")
                            .FontSize(12)
                            .SemiBold();
                    });

                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Invoice Date: {invoice.InvoiceDate:dd MMM yyyy}");
                        column.Item().Text($"Due Date: {(invoice.DueDate?.ToString("dd MMM yyyy") ?? "Not specified")}");
                        column.Item().Text($"Currency: {invoice.CurrencyCode}");
                        column.Item().Text($"Approval Status: {invoice.ApprovalStatus}");
                        column.Item().Text($"Payment Status: {(invoice.IsPaid ? "Paid" : "Outstanding")}");

                        column.Item().PaddingTop(15).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn();
                            });

                            void Row(string label, string value)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                    .Padding(8).Text(label).SemiBold();

                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                    .Padding(8).AlignRight().Text(value);
                            }

                            Row("Invoice Amount", invoice.Amount.ToString("N2"));
                            Row("Paid Amount", invoice.PaidAmount.ToString("N2"));
                            Row("Outstanding Amount", invoice.OutstandingAmount.ToString("N2"));
                        });

                        if (!string.IsNullOrWhiteSpace(invoice.Notes))
                        {
                            column.Item().PaddingTop(15).Text("Notes").Bold();
                            column.Item().Text(invoice.Notes);
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text($"Generated {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC")
                    .FontSize(8)
                    .FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();
    }
}
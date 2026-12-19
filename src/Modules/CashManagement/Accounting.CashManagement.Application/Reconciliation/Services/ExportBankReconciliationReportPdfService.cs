
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.CashManagement.Application.Reconciliation.Services;

public sealed class ExportBankReconciliationReportPdfService
{
    private readonly BankReconciliationReportService _reportService;

    public ExportBankReconciliationReportPdfService(
        BankReconciliationReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        var reports = await _reportService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text("BANK RECONCILIATION REPORT")
                        .FontSize(18)
                        .Bold();

                    header.Item().Text(
                        $"Accounting Book: {accountingBookId}");

                    header.Item().Text(
                        $"Report Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    if (reports.Count == 0)
                    {
                        content.Item().Text(
                            "No reconciliation statements found.");
                        return;
                    }

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                            columns.RelativeColumn(1.0f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Statement").Bold();
                            header.Cell().Element(HeaderStyle).Text("Date").Bold();
                            header.Cell().Element(HeaderStyle).Text("Currency").Bold();
                            header.Cell().Element(HeaderStyle).Text("Opening").Bold();
                            header.Cell().Element(HeaderStyle).Text("Closing").Bold();
                            header.Cell().Element(HeaderStyle).Text("Calculated").Bold();
                            header.Cell().Element(HeaderStyle).Text("Difference").Bold();
                            header.Cell().Element(HeaderStyle).Text("Matched").Bold();
                            header.Cell().Element(HeaderStyle).Text("Supplier Payments").Bold();
                            header.Cell().Element(HeaderStyle).Text("Potential Payments").Bold();
                            header.Cell().Element(HeaderStyle).Text("Unmatched").Bold();
                        });

                        foreach (var item in reports)
                        {
                            AddCell(table, item.StatementNumber);
                            AddCell(table, item.StatementDate.ToString("yyyy-MM-dd"));
                            AddCell(table, item.CurrencyCode);
                            AddCell(table, item.OpeningBalance.ToString("N2"));
                            AddCell(table, item.StatementClosingBalance.ToString("N2"));
                            AddCell(table, item.CalculatedClosingBalance.ToString("N2"));
                            AddCell(table, item.Difference.ToString("N2"));
                            AddCell(table, item.MatchedLines.ToString());
                            AddCell(table, item.SupplierPaymentMatchedLines.ToString());
                            AddCell(table, item.PotentialSupplierPaymentLines.ToString());
                            AddCell(table, item.UnmatchedLines.ToString());
                        }
                    });

                    content.Item().PaddingTop(15)
                        .Text("Reconciliation Summary")
                        .FontSize(12)
                        .Bold();

                    content.Item().Text(
                        $"Statements: {reports.Count} | " +
                        $"Matched lines: {reports.Sum(x => x.MatchedLines)} | " +
                        $"Supplier payment matches: " +
                        $"{reports.Sum(x => x.SupplierPaymentMatchedLines)} | " +
                        $"Potential supplier payments: " +
                        $"{reports.Sum(x => x.PotentialSupplierPaymentLines)} | " +
                        $"Unmatched lines: {reports.Sum(x => x.UnmatchedLines)}");
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static IContainer HeaderStyle(IContainer container)
    {
        return container
            .Background(Colors.Grey.Lighten2)
            .Padding(4);
    }

    private static void AddCell(
        TableDescriptor table,
        string text)
    {
        table.Cell()
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text);
    }
}

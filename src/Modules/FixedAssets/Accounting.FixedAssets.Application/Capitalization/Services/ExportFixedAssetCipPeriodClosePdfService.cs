using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipPeriodClosePdfService
{
    private readonly IFixedAssetCipPeriodCloseReportingService _reportingService;

    public ExportFixedAssetCipPeriodClosePdfService(
        IFixedAssetCipPeriodCloseReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default)
    {
        var report = await _reportingService.GetPeriodCloseReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        if (report is null)
            throw new InvalidOperationException(
                "CIP period close record was not found.");

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text("CIP PERIOD-END CLOSE REPORT")
                        .FontSize(18)
                        .Bold();

                    header.Item().Text(
                        $"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(8);

                    content.Item().Text("Period Details")
                        .FontSize(13)
                        .Bold();

                    content.Item().Text(
                        $"Accounting Book: {report.AccountingBookId}");

                    content.Item().Text(
                        $"Fiscal Period: {report.FiscalPeriodId}");

                    content.Item().Text(
                        $"Period Close ID: {report.PeriodCloseId}");

                    content.Item().Text(
                        $"Status: {report.Status}");

                    content.Item().Text(
                        $"Closed At: {report.ClosedAtUtc:yyyy-MM-dd HH:mm} UTC");

                    content.Item().Text(
                        $"Closed By: {report.ClosedByUserId}");

                    content.Item().Text(
                        $"Total Projects: {report.TotalProjects}");

                    content.Item().Text(
                        $"Reconciled Projects: {report.ReconciledProjects}");

                    content.Item().Text(
                        $"Total Accumulated Cost: {report.CurrencyCode} " +
                        $"{report.TotalAccumulatedCost:N2}");

                    content.Item().Text(
                        $"Closing Comments: {report.ClosingComments ?? "N/A"}");

                    content.Item().PaddingTop(12)
                        .Text("Audit History")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.8f);
                            columns.RelativeColumn(2.2f);
                            columns.RelativeColumn(2.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle)
                                .Text("Action").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Performed At").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Performed By").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Comments").Bold();
                        });

                        foreach (var audit in report.AuditHistory)
                        {
                            AddCell(table, audit.Action);

                            AddCell(
                                table,
                                audit.PerformedAtUtc.ToString(
                                    "yyyy-MM-dd HH:mm:ss"));

                            AddCell(
                                table,
                                audit.PerformedByUserId.ToString());

                            AddCell(
                                table,
                                audit.Comments ?? "N/A");
                        }
                    });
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
            .Padding(5);
    }

    private static void AddCell(TableDescriptor table, string value)
    {
        table.Cell()
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(5)
            .Text(value);
    }
}
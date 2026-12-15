using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipPeriodCloseDashboardPdfService
{
    private readonly IFixedAssetCipPeriodCloseDashboardService _dashboardService;

    public ExportFixedAssetCipPeriodCloseDashboardPdfService(
        IFixedAssetCipPeriodCloseDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var dashboard = await _dashboardService.GetDashboardAsync(
            tenantId,
            companyId,
            cancellationToken);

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
                        .Text("CIP PERIOD-END CLOSE DASHBOARD")
                        .FontSize(18)
                        .Bold();

                    header.Item().Text(
                        $"Generated: {dashboard.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(8);

                    content.Item().Text("Period Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(content, "Total Periods", dashboard.TotalPeriods);
                    AddMetric(content, "Closed Periods", dashboard.ClosedPeriods);
                    AddMetric(content, "Reopened Periods", dashboard.ReopenedPeriods);
                    AddMetric(content, "Reclosed Periods", dashboard.ReclosedPeriods);

                    content.Item().PaddingTop(10)
                        .Text("Reopening Request Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(
                        content,
                        "Pending Requests",
                        dashboard.PendingReopeningRequests);

                    AddMetric(
                        content,
                        "Approved Requests",
                        dashboard.ApprovedReopeningRequests);

                    AddMetric(
                        content,
                        "Rejected Requests",
                        dashboard.RejectedReopeningRequests);

                    content.Item().PaddingTop(10)
                        .Text("Financial Summary")
                        .FontSize(13)
                        .Bold();

                    content.Item().Text(
                        $"Latest Accumulated Cost: " +
                        $"{dashboard.CurrencyCode} {dashboard.TotalAccumulatedCost:N2}");

                    content.Item().PaddingTop(12)
                        .Text("Recent Period Closures")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle)
                                .Text("Fiscal Period").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Closed At UTC").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Status").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Accumulated Cost").Bold();
                        });

                        foreach (var period in dashboard.RecentClosures)
                        {
                            AddCell(
                                table,
                                period.FiscalPeriodId.ToString());

                            AddCell(
                                table,
                                period.ClosedAtUtc.ToString("yyyy-MM-dd"));

                            AddCell(table, period.Status);

                            AddCell(
                                table,
                                $"{period.CurrencyCode} " +
                                $"{period.TotalAccumulatedCost:N2}");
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

    private static void AddMetric(
        ColumnDescriptor column,
        string label,
        int value)
    {
        column.Item().Text($"{label}: {value}");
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
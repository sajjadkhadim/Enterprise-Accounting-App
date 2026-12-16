using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetAlertDashboardPdfService
{
    private readonly IFixedAssetCipBudgetAlertDashboardService _dashboardService;

    public ExportFixedAssetCipBudgetAlertDashboardPdfService(
        IFixedAssetCipBudgetAlertDashboardService dashboardService)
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
                        .Text("CIP BUDGET ALERT DASHBOARD")
                        .FontSize(18)
                        .Bold();

                    header.Item().Text(
                        $"Generated: {dashboard.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(8);

                    content.Item().Text("Alert Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(content, "Total Alerts", dashboard.TotalAlerts);
                    AddMetric(content, "Threshold Alerts", dashboard.ThresholdAlerts);
                    AddMetric(content, "Over-Budget Alerts", dashboard.OverBudgetAlerts);
                    AddMetric(content, "Acknowledged Alerts", dashboard.AcknowledgedAlerts);
                    AddMetric(content, "Unacknowledged Alerts", dashboard.UnacknowledgedAlerts);

                    content.Item().PaddingTop(12)
                        .Text("Recent Budget Alerts")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle)
                                .Text("Alert Type").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Project ID").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Budget").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Accumulated").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Utilization").Bold();
                        });

                        foreach (var alert in dashboard.RecentAlerts)
                        {
                            AddCell(table, alert.AlertType);
                            AddCell(table, alert.CipProjectId.ToString());

                            AddCell(
                                table,
                                alert.ApprovedBudget.ToString("N2"));

                            AddCell(
                                table,
                                alert.AccumulatedCost.ToString("N2"));

                            AddCell(
                                table,
                                $"{alert.UtilizationPercentage:N2}%");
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
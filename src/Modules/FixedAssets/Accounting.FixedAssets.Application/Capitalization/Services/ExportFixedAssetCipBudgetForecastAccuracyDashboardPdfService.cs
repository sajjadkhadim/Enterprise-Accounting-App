
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetForecastAccuracyDashboardPdfService
{
    private readonly IFixedAssetCipBudgetForecastAccuracyDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetForecastAccuracyDashboardPdfService(
        IFixedAssetCipBudgetForecastAccuracyDashboardService dashboardService)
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
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text("CIP BUDGET FORECAST ACCURACY DASHBOARD")
                        .FontSize(17)
                        .Bold();

                    header.Item().Text(
                        $"Generated: {dashboard.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC");

                    header.Item().Text(
                        $"Currency: {dashboard.CurrencyCode}");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(8);

                    content.Item().Text("Accuracy Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(content, "Total Completed Projects",
                        dashboard.TotalCompletedProjects);

                    AddMetric(content, "Projects With Forecast History",
                        dashboard.ProjectsWithForecastHistory);

                    AddMetric(content, "Over-Forecast Projects",
                        dashboard.OverForecastProjects);

                    AddMetric(content, "Under-Forecast Projects",
                        dashboard.UnderForecastProjects);

                    AddMetric(content, "Average Forecast Accuracy",
                        $"{dashboard.AverageForecastAccuracyPercentage:N2}%");

                    AddMetric(content, "Average Absolute Variance",
                        dashboard.AverageAbsoluteVariance.ToString("N2"));

                    AddMetric(content, "Total Latest Forecasted Cost",
                        dashboard.TotalLatestForecastedCost.ToString("N2"));

                    AddMetric(content, "Total Actual Cost",
                        dashboard.TotalActualCost.ToString("N2"));

                    AddMetric(content, "Total Latest Variance",
                        dashboard.TotalLatestVariance.ToString("N2"));

                    content.Item().PaddingTop(12)
                        .Text("Project Accuracy Details")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.8f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle)
                                .Text("Project Code").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Project Name").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Forecast").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Actual Cost").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Variance").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Accuracy").Bold();

                            header.Cell().Element(HeaderStyle)
                                .Text("Snapshots").Bold();
                        });

                        foreach (var accuracy in dashboard.ProjectAccuracies)
                        {
                            AddCell(table, accuracy.ProjectCode);
                            AddCell(table, accuracy.ProjectName);
                            AddCell(table,
                                accuracy.LatestForecastedCost.ToString("N2"));
                            AddCell(table,
                                accuracy.LatestActualCost.ToString("N2"));
                            AddCell(table,
                                accuracy.LatestVariance.ToString("N2"));
                            AddCell(table,
                                $"{accuracy.AverageAccuracyPercentage:N2}%");
                            AddCell(table,
                                accuracy.TotalForecastSnapshots.ToString());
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

    private static void AddMetric(
        ColumnDescriptor column,
        string label,
        string value)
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

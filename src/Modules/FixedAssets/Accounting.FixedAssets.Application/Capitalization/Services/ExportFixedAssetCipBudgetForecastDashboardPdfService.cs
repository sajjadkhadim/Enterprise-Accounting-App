using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetForecastDashboardPdfService
{
    private readonly IFixedAssetCipBudgetForecastDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetForecastDashboardPdfService(
        IFixedAssetCipBudgetForecastDashboardService dashboardService)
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
                        .Text("CIP BUDGET FORECAST DASHBOARD")
                        .FontSize(18)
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

                    content.Item().Text("Forecast Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(content, "Total Projects", dashboard.TotalProjects);
                    AddMetric(content, "Forecasted Over-Budget Projects",
                        dashboard.ForecastedOverBudgetProjects);
                    AddMetric(content, "Total Approved Budget",
                        $"{dashboard.TotalApprovedBudget:N2}");
                    AddMetric(content, "Total Accumulated Cost",
                        $"{dashboard.TotalAccumulatedCost:N2}");
                    AddMetric(content, "Total Forecasted Cost",
                        $"{dashboard.TotalForecastedCost:N2}");
                    AddMetric(content, "Forecasted Budget Variance",
                        $"{dashboard.TotalForecastedVariance:N2}");
                    AddMetric(content, "Average Forecasted Utilization",
                        $"{dashboard.AverageForecastedUtilizationPercentage:N2}%");

                    content.Item().PaddingTop(12)
                        .Text("Project Forecast Details")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Project Code").Bold();
                            header.Cell().Element(HeaderStyle).Text("Project Name").Bold();
                            header.Cell().Element(HeaderStyle).Text("Budget").Bold();
                            header.Cell().Element(HeaderStyle).Text("Accumulated").Bold();
                            header.Cell().Element(HeaderStyle).Text("Forecast").Bold();
                            header.Cell().Element(HeaderStyle).Text("Variance").Bold();
                            header.Cell().Element(HeaderStyle).Text("Utilization").Bold();
                        });

                        foreach (var forecast in dashboard.ProjectForecasts)
                        {
                            AddCell(table, forecast.ProjectCode);
                            AddCell(table, forecast.ProjectName);
                            AddCell(table, forecast.ApprovedBudget.ToString("N2"));
                            AddCell(table, forecast.TotalAccumulatedCost.ToString("N2"));
                            AddCell(table, forecast.ForecastedTotalCost.ToString("N2"));
                            AddCell(table, forecast.ForecastedBudgetVariance.ToString("N2"));
                            AddCell(table,
                                $"{forecast.ForecastedBudgetUtilizationPercentage:N2}%");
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
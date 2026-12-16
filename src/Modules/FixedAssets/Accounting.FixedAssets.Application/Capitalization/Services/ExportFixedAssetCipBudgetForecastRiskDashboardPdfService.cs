using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetForecastRiskDashboardPdfService
{
    private readonly IFixedAssetCipBudgetForecastRiskDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetForecastRiskDashboardPdfService(
        IFixedAssetCipBudgetForecastRiskDashboardService dashboardService)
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
                        .Text("CIP BUDGET FORECAST RISK DASHBOARD")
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

                    content.Item().Text("Risk Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(content, "Total Projects Assessed",
                        dashboard.TotalProjectsAssessed);

                    AddMetric(content, "High Risk Projects",
                        dashboard.HighRiskProjects);

                    AddMetric(content, "Medium Risk Projects",
                        dashboard.MediumRiskProjects);

                    AddMetric(content, "Low Risk Projects",
                        dashboard.LowRiskProjects);

                    AddMetric(content, "Unknown Risk Projects",
                        dashboard.UnknownRiskProjects);

                    AddMetric(content, "Overdue Projects",
                        dashboard.OverdueProjects);

                    AddMetric(content, "Forecast Over-Budget Projects",
                        dashboard.ForecastOverBudgetProjects);

                    AddMetric(content, "Total Approved Budget",
                        dashboard.TotalApprovedBudget.ToString("N2"));

                    AddMetric(content, "Total Forecasted Cost",
                        dashboard.TotalForecastedCost.ToString("N2"));

                    content.Item().PaddingTop(12)
                        .Text("Project Risk Details")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.6f);
                            columns.RelativeColumn(0.9f);
                            columns.RelativeColumn(0.9f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            table.Cell().Element(HeaderStyle)
                                .Text("Project Code").Bold();

                            table.Cell().Element(HeaderStyle)
                                .Text("Project Name").Bold();

                            table.Cell().Element(HeaderStyle)
                                .Text("Overall Risk").Bold();

                            table.Cell().Element(HeaderStyle)
                                .Text("Budget Risk").Bold();

                            table.Cell().Element(HeaderStyle)
                                .Text("Approved Budget").Bold();

                            table.Cell().Element(HeaderStyle)
                                .Text("Forecast Cost").Bold();

                            table.Cell().Element(HeaderStyle)
                                .Text("Schedule Risk").Bold();
                        });

                        foreach (var risk in dashboard.ProjectRisks)
                        {
                            AddCell(table, risk.ProjectCode);
                            AddCell(table, risk.ProjectName);
                            AddCell(table, risk.OverallRiskLevel);
                            AddCell(table, risk.BudgetRiskLevel);
                            AddCell(table, risk.ApprovedBudget.ToString("N2"));
                            AddCell(table,
                                risk.ForecastedTotalCost?.ToString("N2") ?? "N/A");
                            AddCell(table, risk.ScheduleRiskLevel);
                        }
                    });

                    content.Item().PaddingTop(12)
                        .Text("Recommended Actions")
                        .FontSize(13)
                        .Bold();

                    foreach (var risk in dashboard.ProjectRisks)
                    {
                        if (risk.RecommendedActions.Count == 0)
                            continue;

                        content.Item().Text(
                            $"{risk.ProjectCode} - {risk.ProjectName}")
                            .Bold();

                        foreach (var action in risk.RecommendedActions)
                        {
                            content.Item().Text($"• {action}");
                        }
                    }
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
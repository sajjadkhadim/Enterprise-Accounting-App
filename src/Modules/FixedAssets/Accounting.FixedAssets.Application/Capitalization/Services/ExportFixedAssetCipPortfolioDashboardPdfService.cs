using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipPortfolioDashboardPdfService
{
    private readonly IFixedAssetCipPortfolioDashboardService
        _dashboardService;

    public ExportFixedAssetCipPortfolioDashboardPdfService(
        IFixedAssetCipPortfolioDashboardService dashboardService)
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
                page.Margin(35);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text("CIP PROJECT PORTFOLIO DASHBOARD")
                        .FontSize(18)
                        .Bold();

                    header.Item().Text(
                        $"Generated: {dashboard.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC");

                    header.Item().Text($"Currency: {dashboard.CurrencyCode}");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(10);

                    content.Item().Text("Project Statistics")
                        .FontSize(14)
                        .Bold();

                    AddMetric(content, "Total Projects", dashboard.TotalProjects);
                    AddMetric(content, "Active Projects", dashboard.ActiveProjects);
                    AddMetric(content, "Completed Projects", dashboard.CompletedProjects);
                    AddMetric(content, "Capitalized Projects", dashboard.CapitalizedProjects);
                    AddMetric(content, "Cancelled Projects", dashboard.CancelledProjects);
                    AddMetric(content, "Over-Budget Projects", dashboard.OverBudgetProjects);

                    content.Item().PaddingTop(10)
                        .Text("Financial Summary")
                        .FontSize(14)
                        .Bold();

                    AddMetric(content, "Total Approved Budget",
                        dashboard.TotalApprovedBudget.ToString("N2"));

                    AddMetric(content, "Total Accumulated Cost",
                        dashboard.TotalAccumulatedCost.ToString("N2"));

                    AddMetric(content, "Total Budget Variance",
                        dashboard.TotalBudgetVariance.ToString("N2"));

                    AddMetric(content, "Budget Utilization",
                        $"{dashboard.AverageBudgetUtilizationPercentage:N2}%");

                    AddMetric(content, "Total Capitalized Value",
                        dashboard.TotalCapitalizedValue.ToString("N2"));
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
}
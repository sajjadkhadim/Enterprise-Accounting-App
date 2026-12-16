using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipPortfolioDashboardExcelService
{
    private readonly IFixedAssetCipPortfolioDashboardService
        _dashboardService;

    public ExportFixedAssetCipPortfolioDashboardExcelService(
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

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Portfolio Summary");

        summary.Cell("A1").Value = "CIP PROJECT PORTFOLIO DASHBOARD";
        summary.Cell("A1").Style.Font.Bold = true;
        summary.Cell("A1").Style.Font.FontSize = 16;

        summary.Cell("A2").Value = "Generated At (UTC)";
        summary.Cell("B2").Value = dashboard.GeneratedAtUtc;

        summary.Cell("A3").Value = "Currency";
        summary.Cell("B3").Value = dashboard.CurrencyCode;

        summary.Cell("A5").Value = "Metric";
        summary.Cell("B5").Value = "Value";

        var metrics = new (string Name, object Value)[]
        {
            ("Total Projects", dashboard.TotalProjects),
            ("Active Projects", dashboard.ActiveProjects),
            ("Completed Projects", dashboard.CompletedProjects),
            ("Capitalized Projects", dashboard.CapitalizedProjects),
            ("Cancelled Projects", dashboard.CancelledProjects),
            ("Over-Budget Projects", dashboard.OverBudgetProjects),
            ("Total Approved Budget", dashboard.TotalApprovedBudget),
            ("Total Accumulated Cost", dashboard.TotalAccumulatedCost),
            ("Total Budget Variance", dashboard.TotalBudgetVariance),
            ("Budget Utilization (%)",
                dashboard.AverageBudgetUtilizationPercentage),
            ("Total Capitalized Value", dashboard.TotalCapitalizedValue)
        };

        var row = 6;

        foreach (var metric in metrics)
        {
            summary.Cell(row, 1).Value = metric.Name;
            summary.Cell(row, 2).Value =
                XLCellValue.FromObject(metric.Value);
            row++;
        }

        var header = summary.Range("A5:B5");
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.LightGray;

        summary.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
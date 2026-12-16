
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetForecastDashboardExcelService
{
    private readonly IFixedAssetCipBudgetForecastDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetForecastDashboardExcelService(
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

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Forecast Summary");

        summary.Cell("A1").Value = "CIP BUDGET FORECAST DASHBOARD";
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
            ("Forecasted Over-Budget Projects",
                dashboard.ForecastedOverBudgetProjects),
            ("Total Approved Budget", dashboard.TotalApprovedBudget),
            ("Total Accumulated Cost", dashboard.TotalAccumulatedCost),
            ("Total Forecasted Cost", dashboard.TotalForecastedCost),
            ("Total Forecasted Variance", dashboard.TotalForecastedVariance),
            ("Average Forecasted Utilization (%)",
                dashboard.AverageForecastedUtilizationPercentage)
        };

        var row = 6;

        foreach (var metric in metrics)
        {
            summary.Cell(row, 1).Value = metric.Name;
            summary.Cell(row, 2).Value =
                XLCellValue.FromObject(metric.Value);
            row++;
        }

        var summaryHeader = summary.Range("A5:B5");
        summaryHeader.Style.Font.Bold = true;
        summaryHeader.Style.Fill.BackgroundColor = XLColor.LightGray;

        summary.Columns().AdjustToContents();

        var projects = workbook.Worksheets.Add("Project Forecasts");

        var headers = new[]
        {
            "Project ID",
            "Project Code",
            "Project Name",
            "Currency",
            "Approved Budget",
            "Accumulated Cost",
            "Average Daily Cost",
            "Remaining Days",
            "Forecasted Total Cost",
            "Forecasted Variance",
            "Forecasted Utilization (%)",
            "Over Budget"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            projects.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = projects.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        row = 2;

        foreach (var forecast in dashboard.ProjectForecasts)
        {
            projects.Cell(row, 1).Value = forecast.CipProjectId.ToString();
            projects.Cell(row, 2).Value = forecast.ProjectCode;
            projects.Cell(row, 3).Value = forecast.ProjectName;
            projects.Cell(row, 4).Value = forecast.CurrencyCode;
            projects.Cell(row, 5).Value = forecast.ApprovedBudget;
            projects.Cell(row, 6).Value = forecast.TotalAccumulatedCost;
            projects.Cell(row, 7).Value = forecast.AverageDailyCost;
            projects.Cell(row, 8).Value = forecast.RemainingDays;
            projects.Cell(row, 9).Value = forecast.ForecastedTotalCost;
            projects.Cell(row, 10).Value = forecast.ForecastedBudgetVariance;
            projects.Cell(row, 11).Value =
                forecast.ForecastedBudgetUtilizationPercentage;
            projects.Cell(row, 12).Value = forecast.IsForecastOverBudget;

            row++;
        }

        projects.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}


using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetForecastAccuracyDashboardExcelService
{
    private readonly IFixedAssetCipBudgetForecastAccuracyDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetForecastAccuracyDashboardExcelService(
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

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Accuracy Summary");

        summary.Cell("A1").Value =
            "CIP BUDGET FORECAST ACCURACY DASHBOARD";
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
            ("Total Completed Projects", dashboard.TotalCompletedProjects),
            ("Projects With Forecast History", dashboard.ProjectsWithForecastHistory),
            ("Over-Forecast Projects", dashboard.OverForecastProjects),
            ("Under-Forecast Projects", dashboard.UnderForecastProjects),
            ("Average Forecast Accuracy (%)",
                dashboard.AverageForecastAccuracyPercentage),
            ("Average Absolute Variance", dashboard.AverageAbsoluteVariance),
            ("Total Latest Forecasted Cost",
                dashboard.TotalLatestForecastedCost),
            ("Total Actual Cost", dashboard.TotalActualCost),
            ("Total Latest Variance", dashboard.TotalLatestVariance)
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

        var projects = workbook.Worksheets.Add("Project Accuracy");

        var headers = new[]
        {
            "Project ID",
            "Project Code",
            "Project Name",
            "Currency",
            "Total Forecast Snapshots",
            "Average Absolute Variance",
            "Average Accuracy (%)",
            "Latest Forecasted Cost",
            "Latest Actual Cost",
            "Latest Variance",
            "Latest Variance (%)"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            projects.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = projects.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        row = 2;

        foreach (var accuracy in dashboard.ProjectAccuracies)
        {
            projects.Cell(row, 1).Value = accuracy.CipProjectId.ToString();
            projects.Cell(row, 2).Value = accuracy.ProjectCode;
            projects.Cell(row, 3).Value = accuracy.ProjectName;
            projects.Cell(row, 4).Value = accuracy.CurrencyCode;
            projects.Cell(row, 5).Value = accuracy.TotalForecastSnapshots;
            projects.Cell(row, 6).Value = accuracy.AverageAbsoluteVariance;
            projects.Cell(row, 7).Value = accuracy.AverageAccuracyPercentage;
            projects.Cell(row, 8).Value = accuracy.LatestForecastedCost;
            projects.Cell(row, 9).Value = accuracy.LatestActualCost;
            projects.Cell(row, 10).Value = accuracy.LatestVariance;
            projects.Cell(row, 11).Value = accuracy.LatestVariancePercentage;

            row++;
        }

        projects.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}

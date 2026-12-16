using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetForecastRiskDashboardExcelService
{
    private readonly IFixedAssetCipBudgetForecastRiskDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetForecastRiskDashboardExcelService(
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

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Risk Summary");

        summary.Cell("A1").Value =
            "CIP BUDGET FORECAST RISK DASHBOARD";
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
            ("Total Projects Assessed", dashboard.TotalProjectsAssessed),
            ("High Risk Projects", dashboard.HighRiskProjects),
            ("Medium Risk Projects", dashboard.MediumRiskProjects),
            ("Low Risk Projects", dashboard.LowRiskProjects),
            ("Unknown Risk Projects", dashboard.UnknownRiskProjects),
            ("Overdue Projects", dashboard.OverdueProjects),
            ("Forecast Over-Budget Projects",
                dashboard.ForecastOverBudgetProjects),
            ("Total Approved Budget", dashboard.TotalApprovedBudget),
            ("Total Forecasted Cost", dashboard.TotalForecastedCost)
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

        var projects = workbook.Worksheets.Add("Project Risks");

        var headers = new[]
        {
            "Project ID",
            "Project Code",
            "Project Name",
            "Currency",
            "Overall Risk",
            "Budget Risk",
            "Schedule Risk",
            "Approved Budget",
            "Accumulated Cost",
            "Budget Utilization (%)",
            "Forecasted Total Cost",
            "Forecasted Budget Variance",
            "Expected Completion Date (UTC)",
            "Days Until Completion",
            "Is Overdue",
            "Risk Factors",
            "Recommended Actions"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            projects.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = projects.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        row = 2;

        foreach (var risk in dashboard.ProjectRisks)
        {
            projects.Cell(row, 1).Value = risk.CipProjectId.ToString();
            projects.Cell(row, 2).Value = risk.ProjectCode;
            projects.Cell(row, 3).Value = risk.ProjectName;
            projects.Cell(row, 4).Value = risk.CurrencyCode;
            projects.Cell(row, 5).Value = risk.OverallRiskLevel;
            projects.Cell(row, 6).Value = risk.BudgetRiskLevel;
            projects.Cell(row, 7).Value = risk.ScheduleRiskLevel;
            projects.Cell(row, 8).Value = risk.ApprovedBudget;
            projects.Cell(row, 9).Value = risk.TotalAccumulatedCost;
            projects.Cell(row, 10).Value = risk.BudgetUtilizationPercentage;
            projects.Cell(row, 11).Value =
                risk.ForecastedTotalCost ?? 0m;
            projects.Cell(row, 12).Value =
                risk.ForecastedBudgetVariance ?? 0m;
            projects.Cell(row, 13).Value =
                risk.ExpectedCompletionDateUtc?.ToString("yyyy-MM-dd") ?? "";
            projects.Cell(row, 14).Value =
                risk.DaysUntilExpectedCompletion ?? 0;
            projects.Cell(row, 15).Value = risk.IsOverdue;
            projects.Cell(row, 16).Value =
                string.Join("; ", risk.RiskFactors);
            projects.Cell(row, 17).Value =
                string.Join("; ", risk.RecommendedActions);

            row++;
        }

        projects.SheetView.FreezeRows(1);
        projects.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
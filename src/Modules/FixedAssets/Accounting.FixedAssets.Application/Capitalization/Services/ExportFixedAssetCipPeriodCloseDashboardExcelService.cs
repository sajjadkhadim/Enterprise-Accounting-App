using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipPeriodCloseDashboardExcelService
{
    private readonly IFixedAssetCipPeriodCloseDashboardService _dashboardService;

    public ExportFixedAssetCipPeriodCloseDashboardExcelService(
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

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Dashboard Summary");

        summary.Cell("A1").Value = "CIP PERIOD-END CLOSE DASHBOARD";
        summary.Cell("A1").Style.Font.Bold = true;
        summary.Cell("A1").Style.Font.FontSize = 16;

        summary.Cell("A3").Value = "Generated At (UTC)";
        summary.Cell("B3").Value = dashboard.GeneratedAtUtc;

        summary.Cell("A5").Value = "Period Statistics";
        summary.Cell("A5").Style.Font.Bold = true;

        AddMetric(summary, 6, "Total Periods", dashboard.TotalPeriods);
        AddMetric(summary, 7, "Closed Periods", dashboard.ClosedPeriods);
        AddMetric(summary, 8, "Reopened Periods", dashboard.ReopenedPeriods);
        AddMetric(summary, 9, "Reclosed Periods", dashboard.ReclosedPeriods);

        summary.Cell("A11").Value = "Reopening Request Statistics";
        summary.Cell("A11").Style.Font.Bold = true;

        AddMetric(
            summary, 12, "Pending Requests",
            dashboard.PendingReopeningRequests);

        AddMetric(
            summary, 13, "Approved Requests",
            dashboard.ApprovedReopeningRequests);

        AddMetric(
            summary, 14, "Rejected Requests",
            dashboard.RejectedReopeningRequests);

        summary.Cell("A16").Value = "Financial Summary";
        summary.Cell("A16").Style.Font.Bold = true;

        summary.Cell("A17").Value = "Latest Accumulated Cost";
        summary.Cell("B17").Value = dashboard.TotalAccumulatedCost;
        summary.Cell("B17").Style.NumberFormat.Format = "#,##0.00";

        summary.Cell("A18").Value = "Currency";
        summary.Cell("B18").Value = dashboard.CurrencyCode;

        summary.Columns().AdjustToContents();

        var closures = workbook.Worksheets.Add("Recent Closures");

        closures.Cell("A1").Value = "Fiscal Period ID";
        closures.Cell("B1").Value = "Accounting Book ID";
        closures.Cell("C1").Value = "Closed At (UTC)";
        closures.Cell("D1").Value = "Closed By User ID";
        closures.Cell("E1").Value = "Status";
        closures.Cell("F1").Value = "Total Projects";
        closures.Cell("G1").Value = "Reconciled Projects";
        closures.Cell("H1").Value = "Accumulated Cost";
        closures.Cell("I1").Value = "Currency";
        closures.Cell("J1").Value = "Comments";

        closures.Range("A1:J1").Style.Font.Bold = true;

        var row = 2;

        foreach (var period in dashboard.RecentClosures)
        {
            closures.Cell(row, 1).Value = period.FiscalPeriodId.ToString();
            closures.Cell(row, 2).Value = period.AccountingBookId.ToString();
            closures.Cell(row, 3).Value = period.ClosedAtUtc;
            closures.Cell(row, 4).Value = period.ClosedByUserId.ToString();
            closures.Cell(row, 5).Value = period.Status;
            closures.Cell(row, 6).Value = period.TotalProjects;
            closures.Cell(row, 7).Value = period.ReconciledProjects;
            closures.Cell(row, 8).Value = period.TotalAccumulatedCost;
            closures.Cell(row, 8).Style.NumberFormat.Format = "#,##0.00";
            closures.Cell(row, 9).Value = period.CurrencyCode;
            closures.Cell(row, 10).Value = period.ClosingComments ?? string.Empty;

            row++;
        }

        closures.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    private static void AddMetric(
        IXLWorksheet worksheet,
        int row,
        string label,
        int value)
    {
        worksheet.Cell(row, 1).Value = label;
        worksheet.Cell(row, 2).Value = value;
    }
}
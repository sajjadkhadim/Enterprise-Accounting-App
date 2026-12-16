using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetAlertDashboardExcelService
{
    private readonly IFixedAssetCipBudgetAlertDashboardService _dashboardService;

    public ExportFixedAssetCipBudgetAlertDashboardExcelService(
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

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Alert Dashboard");

        summary.Cell("A1").Value = "CIP BUDGET ALERT DASHBOARD";
        summary.Cell("A1").Style.Font.Bold = true;
        summary.Cell("A1").Style.Font.FontSize = 16;

        summary.Cell("A3").Value = "Generated At (UTC)";
        summary.Cell("B3").Value = dashboard.GeneratedAtUtc;
        summary.Cell("B3").Style.DateFormat.Format = "yyyy-MM-dd HH:mm:ss";

        summary.Cell("A5").Value = "Alert Statistics";
        summary.Cell("A5").Style.Font.Bold = true;

        summary.Cell("A6").Value = "Total Alerts";
        summary.Cell("B6").Value = dashboard.TotalAlerts;

        summary.Cell("A7").Value = "Threshold Alerts";
        summary.Cell("B7").Value = dashboard.ThresholdAlerts;

        summary.Cell("A8").Value = "Over-Budget Alerts";
        summary.Cell("B8").Value = dashboard.OverBudgetAlerts;

        summary.Cell("A9").Value = "Acknowledged Alerts";
        summary.Cell("B9").Value = dashboard.AcknowledgedAlerts;

        summary.Cell("A10").Value = "Unacknowledged Alerts";
        summary.Cell("B10").Value = dashboard.UnacknowledgedAlerts;

        summary.Columns().AdjustToContents();

        var alertsSheet = workbook.Worksheets.Add("Recent Alerts");

        alertsSheet.Cell(1, 1).Value = "Alert ID";
        alertsSheet.Cell(1, 2).Value = "Project ID";
        alertsSheet.Cell(1, 3).Value = "Alert Type";
        alertsSheet.Cell(1, 4).Value = "Approved Budget";
        alertsSheet.Cell(1, 5).Value = "Accumulated Cost";
        alertsSheet.Cell(1, 6).Value = "Utilization %";
        alertsSheet.Cell(1, 7).Value = "Created At UTC";
        alertsSheet.Cell(1, 8).Value = "Acknowledged";
        alertsSheet.Cell(1, 9).Value = "Acknowledged By";
        alertsSheet.Cell(1, 10).Value = "Acknowledged At UTC";

        var header = alertsSheet.Range(1, 1, 1, 10);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.LightGray;

        var row = 2;

        foreach (var alert in dashboard.RecentAlerts)
        {
            alertsSheet.Cell(row, 1).Value = alert.Id.ToString();
            alertsSheet.Cell(row, 2).Value = alert.CipProjectId.ToString();
            alertsSheet.Cell(row, 3).Value = alert.AlertType;
            alertsSheet.Cell(row, 4).Value = alert.ApprovedBudget;
            alertsSheet.Cell(row, 5).Value = alert.AccumulatedCost;
            alertsSheet.Cell(row, 6).Value = alert.UtilizationPercentage;
            alertsSheet.Cell(row, 7).Value = alert.CreatedAtUtc;
            alertsSheet.Cell(row, 8).Value = alert.IsAcknowledged;
            alertsSheet.Cell(row, 9).Value =
                alert.AcknowledgedByUserId?.ToString() ?? string.Empty;

            if (alert.AcknowledgedAtUtc.HasValue)
            {
                alertsSheet.Cell(row, 10).Value =
                    alert.AcknowledgedAtUtc.Value;
            }

            row++;
        }

        alertsSheet.Column(4).Style.NumberFormat.Format = "#,##0.00";
        alertsSheet.Column(5).Style.NumberFormat.Format = "#,##0.00";
        alertsSheet.Column(6).Style.NumberFormat.Format = "0.00";
        alertsSheet.Column(7).Style.DateFormat.Format = "yyyy-MM-dd HH:mm:ss";
        alertsSheet.Column(10).Style.DateFormat.Format = "yyyy-MM-dd HH:mm:ss";

        alertsSheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
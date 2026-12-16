using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetAlertNotificationDashboardExcelService
{
    private readonly IFixedAssetCipBudgetAlertNotificationDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetAlertNotificationDashboardExcelService(
        IFixedAssetCipBudgetAlertNotificationDashboardService dashboardService)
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

        var summary = workbook.Worksheets.Add("Notification Summary");

        summary.Cell("A1").Value = "CIP BUDGET ALERT NOTIFICATION DASHBOARD";
        summary.Cell("A1").Style.Font.Bold = true;
        summary.Cell("A1").Style.Font.FontSize = 16;

        summary.Cell("A2").Value = "Generated At (UTC)";
        summary.Cell("B2").Value = dashboard.GeneratedAtUtc;

        summary.Cell("A4").Value = "Metric";
        summary.Cell("B4").Value = "Value";

        var metrics = new (string Name, object Value)[]
        {
            ("Total Notifications", dashboard.TotalNotifications),
            ("Sent Notifications", dashboard.SentNotifications),
            ("Read Notifications", dashboard.ReadNotifications),
            ("Unread Notifications", dashboard.UnreadNotifications),
            ("Unique Recipients", dashboard.UniqueRecipients),
            ("Read Rate (%)", dashboard.ReadRatePercentage)
        };

        var row = 5;

        foreach (var metric in metrics)
        {
            summary.Cell(row, 1).Value = metric.Name;
            summary.Cell(row, 2).Value = XLCellValue.FromObject(metric.Value);
            row++;
        }

        var summaryHeader = summary.Range("A4:B4");
        summaryHeader.Style.Font.Bold = true;
        summaryHeader.Style.Fill.BackgroundColor = XLColor.LightGray;

        summary.Columns().AdjustToContents();

        var recent = workbook.Worksheets.Add("Recent Notifications");

        var headers = new[]
        {
            "Notification ID",
            "Recipient User ID",
            "Title",
            "Message",
            "Type",
            "Channel",
            "Status",
            "Created At (UTC)",
            "Sent At (UTC)",
            "Read At (UTC)"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            recent.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = recent.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        row = 2;

        foreach (var notification in dashboard.RecentNotifications)
        {
            recent.Cell(row, 1).Value = notification.Id.ToString();
            recent.Cell(row, 2).Value = notification.RecipientUserId.ToString();
            recent.Cell(row, 3).Value = notification.Title;
            recent.Cell(row, 4).Value = notification.Message;
            recent.Cell(row, 5).Value = notification.Type.ToString();
            recent.Cell(row, 6).Value = notification.Channel.ToString();
            recent.Cell(row, 7).Value = notification.Status.ToString();
            recent.Cell(row, 8).Value = notification.CreatedAtUtc;
            recent.Cell(row, 9).Value = notification.SentAtUtc;
            recent.Cell(row, 10).Value = notification.ReadAtUtc;

            row++;
        }

        recent.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipBudgetAlertNotificationDashboardPdfService
{
    private readonly IFixedAssetCipBudgetAlertNotificationDashboardService
        _dashboardService;

    public ExportFixedAssetCipBudgetAlertNotificationDashboardPdfService(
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

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text("CIP BUDGET ALERT NOTIFICATION DASHBOARD")
                        .FontSize(16)
                        .Bold();

                    header.Item().Text(
                        $"Generated: {dashboard.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(8);

                    content.Item().Text("Notification Statistics")
                        .FontSize(13)
                        .Bold();

                    AddMetric(content, "Total Notifications", dashboard.TotalNotifications);
                    AddMetric(content, "Sent Notifications", dashboard.SentNotifications);
                    AddMetric(content, "Read Notifications", dashboard.ReadNotifications);
                    AddMetric(content, "Unread Notifications", dashboard.UnreadNotifications);
                    AddMetric(content, "Unique Recipients", dashboard.UniqueRecipients);
                    AddMetric(content, "Read Rate", $"{dashboard.ReadRatePercentage:N2}%");

                    content.Item().PaddingTop(12)
                        .Text("Recent Notifications")
                        .FontSize(13)
                        .Bold();

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Recipient").Bold();
                            header.Cell().Element(HeaderStyle).Text("Title").Bold();
                            header.Cell().Element(HeaderStyle).Text("Status").Bold();
                            header.Cell().Element(HeaderStyle).Text("Read").Bold();
                            header.Cell().Element(HeaderStyle).Text("Created (UTC)").Bold();
                        });

                        foreach (var notification in dashboard.RecentNotifications)
                        {
                            AddCell(table, notification.RecipientUserId.ToString());
                            AddCell(table, notification.Title);
                            AddCell(table, notification.Status.ToString());
                            AddCell(table, notification.ReadAtUtc.HasValue ? "Yes" : "No");
                            AddCell(table, notification.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm"));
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

    private static void AddMetric(ColumnDescriptor column, string label, int value)
    {
        column.Item().Text($"{label}: {value}");
    }

    private static void AddMetric(ColumnDescriptor column, string label, string value)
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
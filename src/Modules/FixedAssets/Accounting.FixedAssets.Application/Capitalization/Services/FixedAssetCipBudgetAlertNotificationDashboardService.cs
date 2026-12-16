using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.Notifications.Application.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetAlertNotificationDashboardService
    : IFixedAssetCipBudgetAlertNotificationDashboardService
{
    private const string ReferenceType = "FixedAssetCipBudgetAlert";

    private readonly INotificationService _notificationService;

    public FixedAssetCipBudgetAlertNotificationDashboardService(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<FixedAssetCipBudgetAlertNotificationDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        var notifications = await _notificationService.GetByReferenceTypeAsync(
            tenantId,
            companyId,
            ReferenceType,
            cancellationToken);

        var total = notifications.Count;
        var sent = notifications.Count(x => x.SentAtUtc.HasValue);
        var read = notifications.Count(x => x.ReadAtUtc.HasValue);
        var unread = notifications.Count(x =>
            x.SentAtUtc.HasValue && !x.ReadAtUtc.HasValue);

        var uniqueRecipients = notifications
            .Select(x => x.RecipientUserId)
            .Distinct()
            .Count();

        var readRate = sent > 0
            ? Math.Round(read / (decimal)sent * 100m, 2)
            : 0m;

        return new FixedAssetCipBudgetAlertNotificationDashboardResponse(
            total,
            sent,
            read,
            unread,
            uniqueRecipients,
            readRate,
            DateTime.UtcNow,
            notifications.Take(10).ToList());
    }
}
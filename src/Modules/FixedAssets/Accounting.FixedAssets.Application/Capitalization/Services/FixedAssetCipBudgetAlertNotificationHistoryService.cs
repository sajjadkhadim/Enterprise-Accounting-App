using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.Notifications.Application.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetAlertNotificationHistoryService
    : IFixedAssetCipBudgetAlertNotificationHistoryService
{
    private const string ReferenceType = "FixedAssetCipBudgetAlert";

    private readonly INotificationService _notificationService;

    public FixedAssetCipBudgetAlertNotificationHistoryService(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<FixedAssetCipBudgetAlertNotificationHistoryResponse>
        GetHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid alertId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            alertId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and alert IDs are required.");
        }

        var notifications = await _notificationService.GetByReferenceAsync(
            tenantId,
            companyId,
            ReferenceType,
            alertId,
            cancellationToken);

        return new FixedAssetCipBudgetAlertNotificationHistoryResponse(
            alertId,
            notifications.Count,
            notifications.Count(x => x.SentAtUtc.HasValue),
            notifications.Count(x => x.ReadAtUtc.HasValue),
            notifications.Count(x => x.SentAtUtc.HasValue && !x.ReadAtUtc.HasValue),
            DateTime.UtcNow,
            notifications);
    }
}
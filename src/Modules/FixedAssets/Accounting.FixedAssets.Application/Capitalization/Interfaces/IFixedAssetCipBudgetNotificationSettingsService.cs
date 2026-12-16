using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetNotificationSettingsService
{
    Task<FixedAssetCipBudgetNotificationSettingsResponse> GetAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipBudgetNotificationSettingsResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        bool enabled,
        IReadOnlyCollection<Guid> recipientUserIds,
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetNotificationSettingsRepository
{
    Task<FixedAssetCipBudgetNotificationSettings?> GetByCompanyAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipBudgetNotificationSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsuranceNotificationSettingsRepository
{
    Task<FixedAssetInsuranceNotificationSettings?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetInsuranceNotificationSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetInsuranceNotificationSettings>> GetAllEnabledAsync(
            CancellationToken cancellationToken = default);
            
    Task AddAsync(
        FixedAssetInsuranceNotificationSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
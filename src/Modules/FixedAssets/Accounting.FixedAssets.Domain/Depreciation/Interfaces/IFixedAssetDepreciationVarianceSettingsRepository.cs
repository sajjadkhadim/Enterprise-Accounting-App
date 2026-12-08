using Accounting.FixedAssets.Domain.Depreciation.Entities;

namespace Accounting.FixedAssets.Domain.Depreciation.Interfaces;

public interface IFixedAssetDepreciationVarianceSettingsRepository
{
    Task<FixedAssetDepreciationVarianceSettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetDepreciationVarianceSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetDepreciationVarianceSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Domain.Depreciation.Entities;

namespace Accounting.FixedAssets.Domain.Depreciation.Interfaces;

public interface IFixedAssetDepreciationAssumptionsRepository
{
    Task<FixedAssetDepreciationAssumptions?> GetEffectiveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetDepreciationAssumptions>> GetHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetDepreciationAssumptions?> GetCurrentForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetDepreciationAssumptions>> GetHistoryThroughDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetDepreciationAssumptions assumptions,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
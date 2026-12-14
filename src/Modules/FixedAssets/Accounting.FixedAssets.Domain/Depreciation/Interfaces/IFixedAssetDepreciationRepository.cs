
using Accounting.FixedAssets.Domain.Depreciation.Entities;

namespace Accounting.FixedAssets.Domain.Depreciation.Interfaces;

public interface IFixedAssetDepreciationRepository
{
    Task<FixedAssetDepreciation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid depreciationId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetDepreciation?> GetByAssetAndPeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetDepreciation>> GetDraftsForUpdateAsync(
        Guid tenantId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<bool> HasRecordsAfterDateAsync(
        Guid tenantId,
        Guid assetId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<bool> HasDraftRecordsAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<bool> HasPostedRecordsAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<decimal> GetTotalUnitsProducedAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default);

    Task<decimal> GetPostedDepreciationTotalUpToDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default);

    Task<decimal> GetPostedDepreciationTotalAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly afterDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetDepreciation>> GetPostedByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetDepreciation>> GetHistoricalMovementsThroughDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetDepreciation depreciation,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

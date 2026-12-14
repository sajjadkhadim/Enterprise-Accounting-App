
namespace Accounting.FixedAssets.Domain.Categories.Interfaces;

using Accounting.FixedAssets.Domain.Categories.Entities;

public interface IFixedAssetCategoryMeasurementHistoryRepository
{
    Task<FixedAssetCategoryMeasurementHistory?> GetEffectiveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        DateOnly effectiveDate,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCategoryMeasurementHistory?> GetCurrentForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCategoryMeasurementHistory>> GetHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCategoryMeasurementHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

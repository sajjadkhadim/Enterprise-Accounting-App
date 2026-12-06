using Accounting.FixedAssets.Domain.Assets.Entities;

namespace Accounting.FixedAssets.Domain.Assets.Interfaces;

public interface IFixedAssetRepository
{
    Task<FixedAsset?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default);

    Task<FixedAsset?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAsset>> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAsset asset,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
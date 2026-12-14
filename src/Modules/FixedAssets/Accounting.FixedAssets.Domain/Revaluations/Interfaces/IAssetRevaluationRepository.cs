using Accounting.FixedAssets.Domain.Revaluations.Entities;

namespace Accounting.FixedAssets.Domain.Revaluations.Interfaces;

public interface IAssetRevaluationRepository
{
    Task<AssetRevaluation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        CancellationToken cancellationToken = default);

    Task<AssetRevaluation?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AssetRevaluation>> GetPostedByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AssetRevaluation>> GetHistoricalMovementsThroughDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly throughDate,
        CancellationToken cancellationToken = default);
        
    Task<bool> ExistsByReferenceNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string referenceNumber,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        AssetRevaluation revaluation,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
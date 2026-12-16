using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipProjectDocumentVersionRepository
{
    Task<IReadOnlyList<FixedAssetCipProjectDocumentVersion>> GetByDocumentAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task<int> GetLatestVersionNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipProjectDocumentVersion version,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipProjectDocumentRepository
{
    Task<FixedAssetCipProjectDocument?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipProjectDocument>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipProjectDocument document,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
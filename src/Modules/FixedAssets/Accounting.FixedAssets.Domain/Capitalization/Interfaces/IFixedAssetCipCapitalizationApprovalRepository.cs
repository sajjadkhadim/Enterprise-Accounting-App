using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipCapitalizationApprovalRepository
{
    Task<FixedAssetCipCapitalizationApproval?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid approvalId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipCapitalizationApproval>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipCapitalizationApproval approval,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
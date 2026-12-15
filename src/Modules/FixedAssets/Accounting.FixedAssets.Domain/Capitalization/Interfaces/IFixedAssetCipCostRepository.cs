
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipCostRepository
{
    Task<FixedAssetCipCost?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid costId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipCost>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipCost cost,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}


using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipProjectRepository
{
    Task<FixedAssetCipProject?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipProject?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string projectCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipProject>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipProject project,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

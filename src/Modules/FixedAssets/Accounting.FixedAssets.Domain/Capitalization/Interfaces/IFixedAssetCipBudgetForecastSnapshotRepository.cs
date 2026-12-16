
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetForecastSnapshotRepository
{
    Task<IReadOnlyList<FixedAssetCipBudgetForecastSnapshot>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipBudgetForecastSnapshot snapshot,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

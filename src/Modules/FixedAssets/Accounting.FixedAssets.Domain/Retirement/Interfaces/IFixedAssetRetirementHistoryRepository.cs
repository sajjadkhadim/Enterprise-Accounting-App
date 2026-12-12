using Accounting.FixedAssets.Domain.Retirement.Entities;

namespace Accounting.FixedAssets.Domain.Retirement.Interfaces;

public interface IFixedAssetRetirementHistoryRepository
{
    Task AddAsync(
        FixedAssetRetirementHistory history,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetRetirementHistory>> GetByRetirementIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
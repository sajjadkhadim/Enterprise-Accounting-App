using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface IFixedAssetLeaseHistoryRepository
{
    Task<IReadOnlyList<FixedAssetLeaseHistory>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetLeaseHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
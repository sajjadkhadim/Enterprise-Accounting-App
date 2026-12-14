using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface IFixedAssetLeaseRepository
{
    Task<FixedAssetLease?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetLease?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string leaseNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetLease>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetLease lease,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
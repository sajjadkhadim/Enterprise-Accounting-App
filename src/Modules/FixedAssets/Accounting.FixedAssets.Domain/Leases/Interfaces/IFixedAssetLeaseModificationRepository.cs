using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface IFixedAssetLeaseModificationRepository
{
    Task<IReadOnlyList<FixedAssetLeaseModification>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetLeaseModification?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid modificationId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetLeaseModification modification,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
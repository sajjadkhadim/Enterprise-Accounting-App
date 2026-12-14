using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface ILeaseLiabilityTransactionRepository
{
    Task<IReadOnlyList<LeaseLiabilityTransaction>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        LeaseLiabilityTransaction transaction,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IReadOnlyCollection<LeaseLiabilityTransaction> transactions,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
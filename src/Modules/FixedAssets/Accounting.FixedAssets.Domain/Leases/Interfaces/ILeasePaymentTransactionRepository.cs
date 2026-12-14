using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface ILeasePaymentTransactionRepository
{
    Task<IReadOnlyList<LeasePaymentTransaction>> GetByScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken = default);

    Task<LeasePaymentTransaction?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid paymentTransactionId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        LeasePaymentTransaction transaction,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
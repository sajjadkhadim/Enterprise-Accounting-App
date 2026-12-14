using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface ILeasePaymentScheduleRepository
{
    Task<IReadOnlyList<LeasePaymentSchedule>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default);

    Task<LeasePaymentSchedule?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IReadOnlyCollection<LeasePaymentSchedule> schedules,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Leases.Repositories;

public sealed class LeasePaymentScheduleRepository : ILeasePaymentScheduleRepository
{
    private readonly AppDbContext _context;

    public LeasePaymentScheduleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LeasePaymentSchedule>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<LeasePaymentSchedule>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.LeaseId == leaseId)
            .OrderBy(x => x.PeriodNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<LeasePaymentSchedule?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<LeasePaymentSchedule>()
            .FirstOrDefaultAsync(
                x =>
                    x.TenantId == tenantId &&
                    x.CompanyId == companyId &&
                    x.AccountingBookId == accountingBookId &&
                    x.Id == scheduleId,
                cancellationToken);
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<LeasePaymentSchedule> schedules,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<LeasePaymentSchedule>()
            .AddRangeAsync(schedules, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

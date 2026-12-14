
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Leases.Repositories;

public sealed class LeasePaymentTransactionRepository
    : ILeasePaymentTransactionRepository
{
    private readonly AppDbContext _context;

    public LeasePaymentTransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LeasePaymentTransaction>> GetByScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<LeasePaymentTransaction>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.PaymentScheduleId == scheduleId)
            .OrderBy(x => x.PaymentDate)
            .ThenBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<LeasePaymentTransaction?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid paymentTransactionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<LeasePaymentTransaction>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.AccountingBookId == accountingBookId
                    && x.Id == paymentTransactionId,
                cancellationToken);
    }

    public async Task AddAsync(
        LeasePaymentTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<LeasePaymentTransaction>()
            .AddAsync(transaction, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

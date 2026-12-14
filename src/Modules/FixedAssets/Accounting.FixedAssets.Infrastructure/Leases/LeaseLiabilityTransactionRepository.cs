
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Leases.Repositories;

public sealed class LeaseLiabilityTransactionRepository
    : ILeaseLiabilityTransactionRepository
{
    private readonly AppDbContext _context;

    public LeaseLiabilityTransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LeaseLiabilityTransaction>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<LeaseLiabilityTransaction>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.LeaseId == leaseId)
            .OrderBy(x => x.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        LeaseLiabilityTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<LeaseLiabilityTransaction>()
            .AddAsync(transaction, cancellationToken);
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<LeaseLiabilityTransaction> transactions,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<LeaseLiabilityTransaction>()
            .AddRangeAsync(transactions, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}


using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Statements.Repositories;

public sealed class BankStatementExceptionHistoryRepository
    : IBankStatementExceptionHistoryRepository
{
    private readonly AppDbContext _context;

    public BankStatementExceptionHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        BankStatementExceptionHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankStatementExceptionHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task<IReadOnlyList<BankStatementExceptionHistory>>
        GetByStatementLineIdAsync(
            Guid statementLineId,
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatementExceptionHistory>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.BankStatementLineId == statementLineId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderBy(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BankStatementExceptionHistory>>
        GetByStatementLineIdsAsync(
            IReadOnlyCollection<Guid> statementLineIds,
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        if (statementLineIds.Count == 0)
            return [];

        return await _context.Set<BankStatementExceptionHistory>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                statementLineIds.Contains(x.BankStatementLineId) &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderBy(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

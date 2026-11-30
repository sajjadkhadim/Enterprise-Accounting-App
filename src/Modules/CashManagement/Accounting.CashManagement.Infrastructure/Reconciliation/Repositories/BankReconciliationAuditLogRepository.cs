using Accounting.CashManagement.Domain.Reconciliation.Entities;
using Accounting.CashManagement.Domain.Reconciliation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Reconciliation.Repositories;

public sealed class BankReconciliationAuditLogRepository
    : IBankReconciliationAuditLogRepository
{
    private readonly AppDbContext _context;

    public BankReconciliationAuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BankReconciliationAuditLog>> GetByStatementIdAsync(
           Guid statementId,
           Guid tenantId,
           Guid companyId,
           CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankReconciliationAuditLog>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.BankStatementId == statementId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderByDescending(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, DateTime>>
        GetLatestReconciliationDatesAsync(
            IReadOnlyCollection<Guid> statementIds,
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        if (statementIds.Count == 0)
            return new Dictionary<Guid, DateTime>();

        var results = await _context
            .Set<BankReconciliationAuditLog>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                statementIds.Contains(x.BankStatementId) &&
                x.Action == "Reconciled")
            .GroupBy(x => x.BankStatementId)
            .Select(group => new
            {
                StatementId = group.Key,
                ReconciledAtUtc = group.Max(x => x.PerformedAtUtc)
            })
            .ToListAsync(cancellationToken);

        return results.ToDictionary(
            x => x.StatementId,
            x => x.ReconciledAtUtc);
    }

    public async Task AddAsync(
        BankReconciliationAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankReconciliationAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
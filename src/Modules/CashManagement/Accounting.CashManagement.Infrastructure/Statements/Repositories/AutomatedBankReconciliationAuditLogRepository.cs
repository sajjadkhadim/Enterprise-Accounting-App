using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Statements.Repositories;

public sealed class AutomatedBankReconciliationAuditLogRepository
    : IAutomatedBankReconciliationAuditLogRepository
{
    private readonly AppDbContext _context;

    public AutomatedBankReconciliationAuditLogRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        AutomatedBankReconciliationAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<AutomatedBankReconciliationAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<AutomatedBankReconciliationAuditLog>> GetByStatementLineIdAsync(
        Guid bankStatementLineId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<AutomatedBankReconciliationAuditLog>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.BankStatementLineId == bankStatementLineId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderBy(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasDecisionAsync(
        Guid bankStatementLineId,
        Guid candidateId,
        string candidateType,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<AutomatedBankReconciliationAuditLog>()
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.BankStatementLineId == bankStatementLineId &&
                x.CandidateId == candidateId &&
                x.CandidateType == candidateType &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
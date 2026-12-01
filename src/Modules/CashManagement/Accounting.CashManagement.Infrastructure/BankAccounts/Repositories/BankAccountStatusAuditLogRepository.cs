
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.BankAccounts.Repositories;

public sealed class BankAccountStatusAuditLogRepository
    : IBankAccountStatusAuditLogRepository
{
    private readonly AppDbContext _context;

    public BankAccountStatusAuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        BankAccountStatusAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankAccountStatusAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<BankAccountStatusAuditLog>>
        GetByBankAccountIdAsync(
            Guid bankAccountId,
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccountStatusAuditLog>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.BankAccountId == bankAccountId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderByDescending(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

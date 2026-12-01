using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Statements.Repositories;

public sealed class BankStatementExceptionAgingSettingsRepository
    : IBankStatementExceptionAgingSettingsRepository
{
    private readonly AppDbContext _context;

    public BankStatementExceptionAgingSettingsRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<BankStatementExceptionAgingSettings?>
        GetByAccountingBookIdAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<BankStatementExceptionAgingSettings>()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task AddAsync(
        BankStatementExceptionAgingSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<BankStatementExceptionAgingSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
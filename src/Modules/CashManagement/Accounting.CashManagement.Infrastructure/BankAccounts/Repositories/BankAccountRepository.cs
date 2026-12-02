
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.BankAccounts.Repositories;

public sealed class BankAccountRepository : IBankAccountRepository
{
    private readonly AppDbContext _context;

    public BankAccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BankAccount?> GetByIdAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccount>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == bankAccountId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<BankAccount?> GetForUpdateAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccount>()
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(
                x => x.Id == bankAccountId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string accountName,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccount>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.AccountName == accountName.Trim(),
                cancellationToken);
    }

    public async Task<bool> GeneralLedgerAccountIsValidAsync(
        Guid tenantId,
        Guid accountingBookId,
        Guid generalLedgerAccountId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from account in _context.Set<Account>().AsNoTracking()
            join chart in _context.Set<ChartOfAccounts>().AsNoTracking()
                on account.ChartOfAccountsId equals chart.Id
            join book in _context.Set<AccountingBook>().AsNoTracking()
                on chart.AccountingBookId equals book.Id
            where account.Id == generalLedgerAccountId &&
                account.TenantId == tenantId &&
                account.IsActive &&
                account.IsPostingAllowed &&
                account.IsCashOrCashEquivalent &&
                chart.TenantId == tenantId &&
                chart.AccountingBookId == accountingBookId &&
                book.TenantId == tenantId &&
                book.Id == accountingBookId
            select account.Id
        ).AnyAsync(cancellationToken);
    }

    public async Task<bool> AccountingBookIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<AccountingBook>()
            .AsNoTracking()
            .AnyAsync(
                x => x.Id == accountingBookId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<BankAccount>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string? searchTerm = null,
        CancellationToken cancellationToken = default,
        BankAccountStatus? status = null,
        string? currencyCode = null)
    {
        var query = _context.Set<BankAccount>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(currencyCode))
        {
            var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

            query = query.Where(x => x.CurrencyCode == normalizedCurrency);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();

            query = query.Where(x =>
                x.AccountName.Contains(term) ||
                (x.BankName != null && x.BankName.Contains(term)) ||
                (x.AccountNumber != null && x.AccountNumber.Contains(term)) ||
                (x.Iban != null && x.Iban.Contains(term)));
        }

        return await query
            .OrderBy(x => x.CurrencyCode)
            .ThenBy(x => x.AccountName)
            .ToListAsync(cancellationToken);
    }


    public async Task AddAsync(
        BankAccount bankAccount,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankAccount>()
            .AddAsync(bankAccount, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

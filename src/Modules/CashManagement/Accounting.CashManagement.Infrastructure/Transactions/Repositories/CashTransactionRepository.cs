
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Transactions.Repositories;

public sealed class CashTransactionRepository : ICashTransactionRepository
{
    private readonly AppDbContext _context;

    public CashTransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CashTransaction?> GetByIdAsync(
        Guid transactionId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == transactionId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<CashTransaction?> GetForUpdateAsync(
    Guid transactionId,
    Guid tenantId,
    Guid companyId,
    CancellationToken cancellationToken = default)
    {
        var transactions = await _context.Set<CashTransaction>()
            .FromSqlInterpolated($"""
            SELECT *
            FROM cash_transactions
            WHERE id = {transactionId}
              AND tenant_id = {tenantId}
              AND company_id = {companyId}
            FOR UPDATE
            """)
            .IgnoreQueryFilters()
            .AsTracking()
            .ToListAsync(cancellationToken);

        return transactions.FirstOrDefault();
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string transactionNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.TransactionNumber == transactionNumber,
                cancellationToken);
    }

    public async Task<bool> BankAccountIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccount>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.Id == bankAccountId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.Status == BankAccountStatus.Active &&
                     x.CurrencyCode == currencyCode,
                cancellationToken);
    }

    public async Task<bool> CounterAccountIsValidAsync(
        Guid tenantId,
        Guid accountingBookId,
        Guid counterAccountId,
        CancellationToken cancellationToken = default)
    {
        var query =
            from account in _context.Set<Account>().IgnoreQueryFilters()
            join chart in _context.Set<ChartOfAccounts>().IgnoreQueryFilters()
                on account.ChartOfAccountsId equals chart.Id
            join book in _context.Set<AccountingBook>().IgnoreQueryFilters()
                on chart.AccountingBookId equals book.Id
            where account.Id == counterAccountId &&
                  account.TenantId == tenantId &&
                  account.IsActive &&
                  account.IsPostingAllowed &&
                  chart.TenantId == tenantId &&
                  chart.AccountingBookId == accountingBookId &&
                  book.TenantId == tenantId &&
                  book.Id == accountingBookId
            select account.Id;

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CashTransaction>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        if (bankAccountId.HasValue)
        {
            query = query.Where(x => x.BankAccountId == bankAccountId.Value);
        }

        return await query
            .OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.TransactionNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasOutstandingTransactionsAsync(
        Guid tenantId,
        Guid companyId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.BankAccountId == bankAccountId &&
                (x.Status == CashTransactionStatus.Draft ||
                 x.Status == CashTransactionStatus.PendingApproval),
                cancellationToken);
    }

    public async Task<CashTransaction?> GetBySourceReferenceAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    string sourceReferenceType,
    Guid sourceReferenceId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.SourceReferenceType == sourceReferenceType &&
                     x.SourceReferenceId == sourceReferenceId,
                cancellationToken);
    }

    public async Task AddAsync(
        CashTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<CashTransaction>()
            .AddAsync(transaction, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}


using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.GeneralLedger.Infrastructure.Accounts;

public sealed class JournalAccountValidator : IJournalAccountValidator
{
    private readonly AppDbContext _context;

    public JournalAccountValidator(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> IsValidPostingAccountAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        return GetValidPostingAccountsQuery(
                tenantId,
                companyId,
                accountingBookId,
                accountId)
            .AnyAsync(cancellationToken);
    }

    public Task<bool> IsValidPostingAccountOfTypeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        AccountType expectedAccountType,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(expectedAccountType))
            return Task.FromResult(false);

        return GetValidPostingAccountsQuery(
                tenantId,
                companyId,
                accountingBookId,
                accountId)
            .AnyAsync(
                account => account.AccountType == expectedAccountType,
                cancellationToken);
    }

    public async Task<CashFlowCategory?> GetPostingAccountCashFlowCategoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            accountId == Guid.Empty)
        {
            return null;
        }

        return await (
            from account in _context.Accounts.AsNoTracking()
            join chart in _context.ChartsOfAccounts.AsNoTracking()
                on account.ChartOfAccountsId equals chart.Id
            join book in _context.AccountingBooks.AsNoTracking()
                on chart.AccountingBookId equals book.Id
            where
                account.Id == accountId &&
                account.TenantId == tenantId &&
                account.IsActive &&
                account.IsPostingAllowed &&
                chart.TenantId == tenantId &&
                chart.IsActive &&
                chart.AccountingBookId == accountingBookId &&
                book.TenantId == tenantId &&
                book.Id == accountingBookId &&
                book.CompanyId == companyId &&
                book.IsActive
            select (CashFlowCategory?)account.CashFlowCategory
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> IsValidPostingAccountOfCategoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        AccountCategory expectedAccountCategory,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(expectedAccountCategory))
            return Task.FromResult(false);

        return GetValidPostingAccountsQuery(
                tenantId,
                companyId,
                accountingBookId,
                accountId)
            .AnyAsync(
                account => account.AccountCategory == expectedAccountCategory,
                cancellationToken);
    }

    private IQueryable<Accounting.Domain.ChartOfAccounts.Entities.Account> GetValidPostingAccountsQuery(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid accountId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            accountId == Guid.Empty)
        {
            return _context.Accounts.Where(_ => false);
        }

        return
            from account in _context.Accounts.AsNoTracking()
            join chart in _context.ChartsOfAccounts.AsNoTracking()
                on account.ChartOfAccountsId equals chart.Id
            join book in _context.AccountingBooks.AsNoTracking()
                on chart.AccountingBookId equals book.Id
            where
                account.Id == accountId &&
                account.TenantId == tenantId &&
                account.IsActive &&
                account.IsPostingAllowed &&
                chart.TenantId == tenantId &&
                chart.IsActive &&
                chart.AccountingBookId == accountingBookId &&
                book.TenantId == tenantId &&
                book.Id == accountingBookId &&
                book.CompanyId == companyId &&
                book.IsActive
            select account;
    }
}

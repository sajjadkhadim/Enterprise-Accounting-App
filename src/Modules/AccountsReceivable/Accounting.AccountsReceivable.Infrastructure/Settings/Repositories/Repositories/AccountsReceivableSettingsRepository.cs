
using Accounting.AccountsReceivable.Domain.Settings.Entities;
using Accounting.AccountsReceivable.Domain.Settings.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsReceivable.Infrastructure.Settings.Repositories;

public class AccountsReceivableSettingsRepository
    : IAccountsReceivableSettingsRepository
{
    private readonly AppDbContext _context;

    public AccountsReceivableSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AccountsReceivableSettings?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<AccountsReceivableSettings>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task<bool> AccountsAreValidAsync(
        Guid tenantId,
        Guid accountingBookId,
        Guid receivableControlAccountId,
        Guid? outputVatAccountId,
        CancellationToken cancellationToken = default)
    {
        var accountIds = new List<Guid>
        {
            receivableControlAccountId
        };

        if (outputVatAccountId.HasValue)
            accountIds.Add(outputVatAccountId.Value);

        if (accountIds.Distinct().Count() != accountIds.Count)
            return false;

        var validAccountIds = await (
            from account in _context.Set<Account>()
            join chart in _context.Set<ChartOfAccounts>()
                on account.ChartOfAccountsId equals chart.Id
            join book in _context.Set<AccountingBook>()
                on chart.AccountingBookId equals book.Id
            where account.TenantId == tenantId &&
                  chart.TenantId == tenantId &&
                  book.TenantId == tenantId &&
                  book.Id == accountingBookId &&
                  accountIds.Contains(account.Id) &&
                  account.IsActive &&
                  account.IsPostingAllowed
            select account.Id
        ).Distinct().ToListAsync(cancellationToken);

        return accountIds.All(id => validAccountIds.Contains(id));
    }

    public async Task AddAsync(
        AccountsReceivableSettings settings,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<AccountsReceivableSettings>()
            .AddAsync(settings, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

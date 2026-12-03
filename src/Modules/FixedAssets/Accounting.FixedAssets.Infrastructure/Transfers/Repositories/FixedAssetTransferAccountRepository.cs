
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Transfers.Repositories;

public sealed class FixedAssetTransferAccountRepository
    : IFixedAssetTransferAccountRepository
{
    private readonly AppDbContext _context;

    public FixedAssetTransferAccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsValidPostingAccountAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        if (accountId == Guid.Empty)
            return false;

        var validBook = await _context.Set<AccountingBook>()
            .AnyAsync(
                x => x.Id == accountingBookId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.IsActive,
                cancellationToken);

        if (!validBook)
            return false;

        return await (
            from account in _context.Set<Account>()
            join chart in _context.Set<ChartOfAccounts>()
                on account.ChartOfAccountsId equals chart.Id
            where account.Id == accountId
                  && account.TenantId == tenantId
                  && account.IsActive
                  && account.IsPostingAllowed
                  && chart.TenantId == tenantId
                  && chart.AccountingBookId == accountingBookId
            select account.Id
        ).AnyAsync(cancellationToken);
    }
}

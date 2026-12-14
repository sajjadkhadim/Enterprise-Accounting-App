
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Impairment.Repositories;

public sealed class FixedAssetImpairmentAccountsRepository
    : IFixedAssetImpairmentAccountsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetImpairmentAccountsRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetImpairmentAccounts?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetImpairmentAccounts>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetImpairmentAccounts accounts,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetImpairmentAccounts>()
            .AddAsync(accounts, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

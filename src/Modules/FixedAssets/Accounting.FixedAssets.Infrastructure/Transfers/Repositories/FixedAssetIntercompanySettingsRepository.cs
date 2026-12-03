
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Transfers.Repositories;

public sealed class FixedAssetIntercompanySettingsRepository
    : IFixedAssetIntercompanySettingsRepository
{
    private readonly AppDbContext _context;

    public FixedAssetIntercompanySettingsRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetIntercompanySettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetIntercompanySettings>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public Task AddAsync(
        FixedAssetIntercompanySettings settings,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetIntercompanySettings>()
            .AddAsync(settings, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

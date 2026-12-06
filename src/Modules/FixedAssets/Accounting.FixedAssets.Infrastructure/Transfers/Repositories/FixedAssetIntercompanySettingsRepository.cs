
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.FixedAssets.Application.Exceptions;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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

    public Task<bool> AccountingBookBelongsToCompanyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<AccountingBook>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.Id == accountingBookId,
                cancellationToken);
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

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new FixedAssetIntercompanySettingsConcurrencyException(
                "Intercompany settings were modified by another user. " +
                "Reload the settings and try again.",
                exception);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException postgresException &&
                  postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new FixedAssetIntercompanySettingsConcurrencyException(
                "Intercompany settings already exist for this company and accounting book. " +
                "Reload the settings and try again.",
                exception);
        }
    }
}

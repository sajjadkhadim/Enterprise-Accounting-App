
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipPeriodCloseRepository
    : IFixedAssetCipPeriodCloseRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipPeriodCloseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipPeriodClose?> GetByPeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipPeriodClose>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.FiscalPeriodId == fiscalPeriodId,
                cancellationToken);
    }

    public async Task<FixedAssetCipPeriodClose?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipPeriodClose>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.Id == periodCloseId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipPeriodClose>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetCipPeriodClose>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderByDescending(x => x.ClosedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipPeriodClose periodClose,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetCipPeriodClose>()
            .AddAsync(periodClose, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

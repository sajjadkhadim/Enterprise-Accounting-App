
using Accounting.FixedAssets.Domain.Inventory.Entities;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Inventory.Repositories;

public sealed class FixedAssetBarcodeScanRepository
    : IFixedAssetBarcodeScanRepository
{
    private readonly AppDbContext _context;

    public FixedAssetBarcodeScanRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetBarcodeScan scan,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetBarcodeScan>()
            .AddAsync(scan, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetBarcodeScan>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBarcodeScan>()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.FixedAssetId == fixedAssetId)
            .OrderByDescending(x => x.ScannedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetBarcodeScan>> GetByBarcodeAsync(
        Guid tenantId,
        Guid companyId,
        Guid barcodeId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBarcodeScan>()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.BarcodeId == barcodeId)
            .OrderByDescending(x => x.ScannedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

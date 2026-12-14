
using Accounting.FixedAssets.Domain.Inventory.Entities;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Inventory.Repositories;

public sealed class FixedAssetBarcodeRepository : IFixedAssetBarcodeRepository
{
    private readonly AppDbContext _context;

    public FixedAssetBarcodeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetBarcode?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid barcodeId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBarcode>()
            .FirstOrDefaultAsync(
                x => x.Id == barcodeId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<FixedAssetBarcode?> GetByValueAsync(
        Guid tenantId,
        Guid companyId,
        string barcodeValue,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBarcode>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.BarcodeValue == barcodeValue,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetBarcode>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBarcode>()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId
                        && x.FixedAssetId == fixedAssetId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetBarcode barcode,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetBarcode>()
            .AddAsync(barcode, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

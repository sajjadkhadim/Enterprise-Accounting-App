using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceVendorRepository
    : IFixedAssetMaintenanceVendorRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceVendorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetMaintenanceVendor?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendor>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.Id == vendorId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendor>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<FixedAssetMaintenanceVendor>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (!includeInactive)
            query = query.Where(x => x.IsActive);

        return await query
            .OrderBy(x => x.VendorName)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid tenantId,
        Guid companyId,
        string vendorName,
        Guid? excludeVendorId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = vendorName.Trim().ToLower();

        var query = _context.Set<FixedAssetMaintenanceVendor>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.VendorName.ToLower() == normalizedName);

        if (excludeVendorId.HasValue)
            query = query.Where(x => x.Id != excludeVendorId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceVendor vendor,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetMaintenanceVendor>()
            .AddAsync(vendor, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
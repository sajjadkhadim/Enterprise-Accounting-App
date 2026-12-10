using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorRepository
{
    Task<FixedAssetMaintenanceVendor?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceVendor>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        Guid tenantId,
        Guid companyId,
        string vendorName,
        Guid? excludeVendorId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceVendor vendor,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
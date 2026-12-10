using Accounting.FixedAssets.Application.Maintenance.DTOs;

namespace Accounting.FixedAssets.Application.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorService
{
    Task<MaintenanceVendorDto> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateMaintenanceVendorRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorDto> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        UpdateMaintenanceVendorRequest request,
        CancellationToken cancellationToken = default);

    Task<MaintenanceVendorDto?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MaintenanceVendorDto>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default);
}
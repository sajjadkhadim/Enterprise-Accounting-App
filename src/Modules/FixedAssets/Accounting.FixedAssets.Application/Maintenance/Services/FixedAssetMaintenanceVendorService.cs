using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Maintenance.DTOs;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class FixedAssetMaintenanceVendorService
    : IFixedAssetMaintenanceVendorService
{
    private readonly IFixedAssetMaintenanceVendorRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public FixedAssetMaintenanceVendorService(
        IFixedAssetMaintenanceVendorRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<MaintenanceVendorDto> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateMaintenanceVendorRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var exists = await _repository.ExistsByNameAsync(
                tenantId,
                companyId,
                request.VendorName,
                cancellationToken: ct);

            if (exists)
                throw new InvalidOperationException(
                    "A maintenance vendor with this name already exists.");

            var vendor = new FixedAssetMaintenanceVendor(
                tenantId,
                companyId,
                request.VendorName,
                request.ContactPerson,
                request.Email,
                request.Phone,
                request.Address,
                request.TaxRegistrationNumber,
                request.Notes);

            await _repository.AddAsync(vendor, ct);
            await _repository.SaveChangesAsync(ct);

            return Map(vendor);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorDto> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        UpdateMaintenanceVendorRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var vendor = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                vendorId,
                ct);

            if (vendor is null)
                throw new KeyNotFoundException("Maintenance vendor not found.");

            var exists = await _repository.ExistsByNameAsync(
                tenantId,
                companyId,
                request.VendorName,
                vendorId,
                ct);

            if (exists)
                throw new InvalidOperationException(
                    "A maintenance vendor with this name already exists.");

            vendor.Update(
                request.VendorName,
                request.ContactPerson,
                request.Email,
                request.Phone,
                request.Address,
                request.TaxRegistrationNumber,
                request.Notes);

            await _repository.SaveChangesAsync(ct);

            return Map(vendor);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorDto?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default)
    {
        var vendor = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            vendorId,
            cancellationToken);

        return vendor is null ? null : Map(vendor);
    }

    public async Task<IReadOnlyList<MaintenanceVendorDto>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var vendors = await _repository.GetAllAsync(
            tenantId,
            companyId,
            includeInactive,
            cancellationToken);

        return vendors.Select(Map).ToList();
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var vendor = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                vendorId,
                ct);

            if (vendor is null)
                throw new KeyNotFoundException("Maintenance vendor not found.");

            vendor.Deactivate();

            await _repository.SaveChangesAsync(ct);
            return vendor;
        }, cancellationToken);
    }

    public async Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid vendorId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var vendor = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                vendorId,
                ct);

            if (vendor is null)
                throw new KeyNotFoundException("Maintenance vendor not found.");

            vendor.Activate();

            await _repository.SaveChangesAsync(ct);
            return vendor;
        }, cancellationToken);
    }

    private static MaintenanceVendorDto Map(
        FixedAssetMaintenanceVendor vendor)
    {
        return new MaintenanceVendorDto(
            Id: vendor.Id,
            VendorName: vendor.VendorName,
            ContactPerson: vendor.ContactPerson,
            Email: vendor.Email,
            Phone: vendor.Phone,
            Address: vendor.Address,
            TaxRegistrationNumber: vendor.TaxRegistrationNumber,
            Notes: vendor.Notes,
            IsActive: vendor.IsActive,
            CreatedAtUtc: vendor.CreatedAtUtc,
            UpdatedAtUtc: vendor.UpdatedAtUtc);
    }
}
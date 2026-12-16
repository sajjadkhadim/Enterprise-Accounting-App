
using Accounting.Inventory.Application.Warehouse.DTOs;
using Accounting.Inventory.Application.Warehouse.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using WarehouseLocationEntity = Accounting.Inventory.Domain.Warehouse.Entities.WarehouseLocation;

namespace Accounting.Inventory.Application.Warehouse.Services;

public sealed class WarehouseLocationService : IWarehouseLocationService
{
    private readonly IWarehouseLocationRepository _locationRepository;
    private readonly IWarehouseRepository _warehouseRepository;

    public WarehouseLocationService(
        IWarehouseLocationRepository locationRepository,
        IWarehouseRepository warehouseRepository)
    {
        _locationRepository = locationRepository;
        _warehouseRepository = warehouseRepository;
    }

    public async Task<WarehouseLocationResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        string locationCode,
        string locationName,
        string? description = null,
        string? aisle = null,
        string? rack = null,
        string? shelf = null,
        string? bin = null,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        if (warehouse is null)
            throw new KeyNotFoundException("Warehouse was not found.");

        if (!warehouse.IsActive)
            throw new InvalidOperationException(
                "Cannot add locations to an inactive warehouse.");

        var existing = await _locationRepository.GetByCodeAsync(
            tenantId, companyId, warehouseId, locationCode, cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "A location with this code already exists in the warehouse.");

        var location = new WarehouseLocationEntity(
            tenantId,
            companyId,
            warehouseId,
            locationCode,
            locationName,
            description,
            aisle,
            rack,
            shelf,
            bin);

        await _locationRepository.AddAsync(location, cancellationToken);
        await _locationRepository.SaveChangesAsync(cancellationToken);

        return Map(location);
    }

    public async Task<WarehouseLocationResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var location = await GetLocationAsync(
            tenantId, companyId, warehouseId, locationId, cancellationToken);

        return Map(location);
    }

    public async Task<IReadOnlyList<WarehouseLocationResponse>>
        GetAllByWarehouseAsync(
            Guid tenantId,
            Guid companyId,
            Guid warehouseId,
            CancellationToken cancellationToken = default)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        if (warehouse is null)
            throw new KeyNotFoundException("Warehouse was not found.");

        var locations = await _locationRepository.GetAllByWarehouseAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        return locations.Select(Map).ToList();
    }

    public async Task<WarehouseLocationResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        string locationName,
        string? description,
        string? aisle,
        string? rack,
        string? shelf,
        string? bin,
        CancellationToken cancellationToken = default)
    {
        var location = await GetLocationAsync(
            tenantId, companyId, warehouseId, locationId, cancellationToken);

        location.UpdateDetails(
            locationName, description, aisle, rack, shelf, bin);

        await _locationRepository.SaveChangesAsync(cancellationToken);

        return Map(location);
    }

    public async Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var location = await GetLocationAsync(
            tenantId, companyId, warehouseId, locationId, cancellationToken);

        location.Activate();

        await _locationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default)
    {
        var location = await GetLocationAsync(
            tenantId, companyId, warehouseId, locationId, cancellationToken);

        location.Deactivate();

        await _locationRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<WarehouseLocationEntity> GetLocationAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken)
    {
        var location = await _locationRepository.GetByIdAsync(
            tenantId, companyId, warehouseId, locationId, cancellationToken);

        return location ?? throw new KeyNotFoundException(
            "Warehouse location was not found.");
    }

    private static WarehouseLocationResponse Map(
        WarehouseLocationEntity location)
    {
        return new WarehouseLocationResponse
        {
            Id = location.Id,
            CompanyId = location.CompanyId,
            WarehouseId = location.WarehouseId,
            LocationCode = location.LocationCode,
            LocationName = location.LocationName,
            Description = location.Description,
            Aisle = location.Aisle,
            Rack = location.Rack,
            Shelf = location.Shelf,
            Bin = location.Bin,
            IsActive = location.IsActive
        };
    }
}


using Accounting.Inventory.Application.Warehouse.DTOs;
using Accounting.Inventory.Application.Warehouse.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using WarehouseEntity = Accounting.Inventory.Domain.Warehouse.Entities.Warehouse;

namespace Accounting.Inventory.Application.Warehouse.Services;

public sealed class WarehouseService : IWarehouseService
{
    private readonly IWarehouseRepository _repository;

    public WarehouseService(IWarehouseRepository repository)
    {
        _repository = repository;
    }

    public async Task<WarehouseResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        string warehouseCode,
        string warehouseName,
        string? description = null,
        string? address = null,
        string? contactPerson = null,
        string? contactNumber = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByCodeAsync(
            tenantId, companyId, warehouseCode, cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                $"Warehouse code '{warehouseCode}' already exists.");

        var warehouse = new WarehouseEntity(
            tenantId,
            companyId,
            warehouseCode,
            warehouseName,
            description,
            address,
            contactPerson,
            contactNumber);

        await _repository.AddAsync(warehouse, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(warehouse);
    }

    public async Task<WarehouseResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _repository.GetByIdAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        return warehouse is null ? null : Map(warehouse);
    }

    public async Task<IReadOnlyList<WarehouseResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var warehouses = await _repository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return warehouses.Select(Map).ToList();
    }

    public async Task<WarehouseResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        string warehouseName,
        string? description,
        string? address,
        string? contactPerson,
        string? contactNumber,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await GetRequiredWarehouseAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        warehouse.UpdateDetails(
            warehouseName,
            description,
            address,
            contactPerson,
            contactNumber);

        await _repository.SaveChangesAsync(cancellationToken);

        return Map(warehouse);
    }

    public async Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await GetRequiredWarehouseAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        warehouse.Activate();
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await GetRequiredWarehouseAsync(
            tenantId, companyId, warehouseId, cancellationToken);

        warehouse.Deactivate();
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<WarehouseEntity> GetRequiredWarehouseAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
                   tenantId, companyId, warehouseId, cancellationToken)
               ?? throw new KeyNotFoundException(
                   "Warehouse was not found.");
    }

    private static WarehouseResponse Map(WarehouseEntity warehouse)
    {
        return new WarehouseResponse
        {
            Id = warehouse.Id,
            CompanyId = warehouse.CompanyId,
            WarehouseCode = warehouse.WarehouseCode,
            WarehouseName = warehouse.WarehouseName,
            Description = warehouse.Description,
            Address = warehouse.Address,
            ContactPerson = warehouse.ContactPerson,
            ContactNumber = warehouse.ContactNumber,
            IsActive = warehouse.IsActive
        };
    }
}

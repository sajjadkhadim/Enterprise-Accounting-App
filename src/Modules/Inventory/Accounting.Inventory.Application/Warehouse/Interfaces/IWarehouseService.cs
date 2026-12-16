
using Accounting.Inventory.Application.Warehouse.DTOs;

namespace Accounting.Inventory.Application.Warehouse.Interfaces;

public interface IWarehouseService
{
    Task<WarehouseResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        string warehouseCode,
        string warehouseName,
        string? description = null,
        string? address = null,
        string? contactPerson = null,
        string? contactNumber = null,
        CancellationToken cancellationToken = default);

    Task<WarehouseResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WarehouseResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<WarehouseResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        string warehouseName,
        string? description,
        string? address,
        string? contactPerson,
        string? contactNumber,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default);
}

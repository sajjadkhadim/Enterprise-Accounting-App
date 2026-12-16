
using Accounting.Inventory.Application.Warehouse.DTOs;

namespace Accounting.Inventory.Application.Warehouse.Interfaces;

public interface IWarehouseLocationService
{
    Task<WarehouseLocationResponse> CreateAsync(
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
        CancellationToken cancellationToken = default);

    Task<WarehouseLocationResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WarehouseLocationResponse>> GetAllByWarehouseAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default);

    Task<WarehouseLocationResponse> UpdateAsync(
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
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default);
}

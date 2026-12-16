
using Accounting.Inventory.Domain.Warehouse.Entities;

namespace Accounting.Inventory.Domain.Warehouse.Interfaces;

public interface IWarehouseLocationRepository
{
    Task<WarehouseLocation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken = default);

    Task<WarehouseLocation?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        string locationCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WarehouseLocation>> GetAllByWarehouseAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        WarehouseLocation location,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

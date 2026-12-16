
using Accounting.Inventory.Domain.Warehouse.Entities;
using WarehouseEntity = Accounting.Inventory.Domain.Warehouse.Entities.Warehouse;

namespace Accounting.Inventory.Domain.Warehouse.Interfaces;

public interface IWarehouseRepository
{
    Task<WarehouseEntity?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        CancellationToken cancellationToken = default);

    Task<WarehouseEntity?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string warehouseCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WarehouseEntity>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        WarehouseEntity warehouse,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

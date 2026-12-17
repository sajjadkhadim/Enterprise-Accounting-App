
using Accounting.Inventory.Domain.Adjustments.Entities;

namespace Accounting.Inventory.Domain.Adjustments.Interfaces;

public interface IInventoryAdjustmentRepository
{
    Task<InventoryAdjustment?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid adjustmentId,
        CancellationToken cancellationToken = default);

    Task<InventoryAdjustment?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string adjustmentNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryAdjustment>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryAdjustment adjustment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

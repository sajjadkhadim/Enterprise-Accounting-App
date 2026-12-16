
using Accounting.Inventory.Domain.Item.Entities;

namespace Accounting.Inventory.Domain.Item.Interfaces;

public interface IInventoryItemRepository
{
    Task<InventoryItem?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default);

    Task<InventoryItem?> GetByCodeAsync(
        Guid tenantId,
        Guid companyId,
        string itemCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryItem>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryItem item,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

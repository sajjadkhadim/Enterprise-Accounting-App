
using Accounting.Inventory.Application.Item.DTOs;

namespace Accounting.Inventory.Application.Item.Interfaces;

public interface IInventoryItemService
{
    Task<InventoryItemResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        string itemCode,
        string itemName,
        string unitOfMeasure,
        string itemType = "Stock",
        string? description = null,
        CancellationToken cancellationToken = default);

    Task<InventoryItemResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryItemResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<InventoryItemResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        string itemName,
        string unitOfMeasure,
        string itemType,
        string? description = null,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default);
}

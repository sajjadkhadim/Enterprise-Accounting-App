
using Accounting.Inventory.Application.Item.DTOs;
using Accounting.Inventory.Application.Item.Interfaces;
using Accounting.Inventory.Domain.Item.Entities;
using Accounting.Inventory.Domain.Item.Interfaces;

namespace Accounting.Inventory.Application.Item.Services;

public sealed class InventoryItemService : IInventoryItemService
{
    private readonly IInventoryItemRepository _repository;

    public InventoryItemService(IInventoryItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<InventoryItemResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        string itemCode,
        string itemName,
        string unitOfMeasure,
        string itemType = "Stock",
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByCodeAsync(
            tenantId, companyId, itemCode, cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                $"Item code '{itemCode}' already exists.");

        var item = new InventoryItem(
            tenantId,
            companyId,
            itemCode,
            itemName,
            unitOfMeasure,
            itemType,
            description);

        await _repository.AddAsync(item, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(item);
    }

    public async Task<InventoryItemResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(
            tenantId, companyId, itemId, cancellationToken);

        return item is null ? null : Map(item);
    }

    public async Task<IReadOnlyList<InventoryItemResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return items.Select(Map).ToList();
    }

    public async Task<InventoryItemResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        string itemName,
        string unitOfMeasure,
        string itemType,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(
            tenantId, companyId, itemId, cancellationToken);

        if (item is null)
            throw new KeyNotFoundException("Inventory item was not found.");

        item.UpdateDetails(itemName, unitOfMeasure, itemType, description);

        await _repository.SaveChangesAsync(cancellationToken);

        return Map(item);
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredItemAsync(
            tenantId, companyId, itemId, cancellationToken);

        item.Deactivate();
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var item = await GetRequiredItemAsync(
            tenantId, companyId, itemId, cancellationToken);

        item.Activate();
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<InventoryItem> GetRequiredItemAsync(
        Guid tenantId,
        Guid companyId,
        Guid itemId,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
                   tenantId, companyId, itemId, cancellationToken)
               ?? throw new KeyNotFoundException(
                   "Inventory item was not found.");
    }

    private static InventoryItemResponse Map(InventoryItem item)
    {
        return new InventoryItemResponse
        {
            Id = item.Id,
            CompanyId = item.CompanyId,
            ItemCode = item.ItemCode,
            ItemName = item.ItemName,
            Description = item.Description,
            UnitOfMeasure = item.UnitOfMeasure,
            ItemType = item.ItemType,
            IsActive = item.IsActive
        };
    }
}

namespace Accounting.Inventory.Application.Adjustments.DTOs;

public sealed class InventoryAdjustmentLineResponse
{
    public Guid Id { get; init; }
    public Guid InventoryItemId { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid? WarehouseLocationId { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitCost { get; init; }
    public decimal LineTotal { get; init; }
}
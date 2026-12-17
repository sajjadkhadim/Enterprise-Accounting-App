namespace Accounting.Inventory.Application.Adjustments.DTOs;

public sealed class CreateInventoryAdjustmentLineRequest
{
    public Guid InventoryItemId { get; init; }
    public Guid? WarehouseLocationId { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitCost { get; init; }
}
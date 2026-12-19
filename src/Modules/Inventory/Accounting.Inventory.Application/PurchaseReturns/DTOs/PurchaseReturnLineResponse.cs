namespace Accounting.Inventory.Application.PurchaseReturns.DTOs;

public sealed class PurchaseReturnLineResponse
{
    public Guid Id { get; set; }

    public Guid GoodsReceiptLineId { get; set; }

    public Guid InventoryItemId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid? WarehouseLocationId { get; set; }

    public decimal ReturnQuantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal LineTotal { get; set; }
}
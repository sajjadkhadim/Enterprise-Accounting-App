namespace Accounting.Inventory.Application.GoodsReceipts.DTOs;

public sealed class CreateGoodsReceiptLineRequest
{
    public Guid InventoryItemId { get; set; }

    public Guid? WarehouseLocationId { get; set; }

    public decimal ReceivedQuantity { get; set; }

    public decimal UnitCost { get; set; }
    
    public Guid? PurchaseOrderLineId { get; set; }
}
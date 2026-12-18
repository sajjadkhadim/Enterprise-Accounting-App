namespace Accounting.Inventory.Application.GoodsReceipts.DTOs;

public sealed class GoodsReceiptLineResponse
{
    public Guid Id { get; set; }
    public Guid InventoryItemId { get; set; }
    public Guid? PurchaseOrderLineId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? WarehouseLocationId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}
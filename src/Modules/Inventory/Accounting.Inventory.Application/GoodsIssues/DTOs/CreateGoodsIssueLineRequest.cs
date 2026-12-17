namespace Accounting.Inventory.Application.GoodsIssues.DTOs;

public class CreateGoodsIssueLineRequest
{
    public Guid InventoryItemId { get; set; }
    public Guid? WarehouseLocationId { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal UnitCost { get; set; }
}
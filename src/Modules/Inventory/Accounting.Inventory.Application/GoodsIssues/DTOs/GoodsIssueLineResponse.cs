namespace Accounting.Inventory.Application.GoodsIssues.DTOs;

public class GoodsIssueLineResponse
{
    public Guid Id { get; set; }
    public Guid InventoryItemId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? WarehouseLocationId { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}
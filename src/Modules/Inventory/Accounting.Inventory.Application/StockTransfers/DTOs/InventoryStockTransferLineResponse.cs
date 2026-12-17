namespace Accounting.Inventory.Application.StockTransfers.DTOs;

public sealed class InventoryStockTransferLineResponse
{
    public Guid Id { get; set; }
    public Guid InventoryItemId { get; set; }
    public Guid SourceWarehouseId { get; set; }
    public Guid DestinationWarehouseId { get; set; }
    public Guid? SourceWarehouseLocationId { get; set; }
    public Guid? DestinationWarehouseLocationId { get; set; }
    public decimal TransferQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}
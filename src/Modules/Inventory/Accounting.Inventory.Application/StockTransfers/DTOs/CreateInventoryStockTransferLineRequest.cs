
namespace Accounting.Inventory.Application.StockTransfers.DTOs;

public sealed class CreateInventoryStockTransferLineRequest
{
    public Guid InventoryItemId { get; set; }
    public Guid? SourceWarehouseLocationId { get; set; }
    public Guid? DestinationWarehouseLocationId { get; set; }
    public decimal TransferQuantity { get; set; }
    public decimal UnitCost { get; set; }
}

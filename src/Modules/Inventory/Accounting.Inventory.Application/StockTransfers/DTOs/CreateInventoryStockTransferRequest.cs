
namespace Accounting.Inventory.Application.StockTransfers.DTOs;

public sealed class CreateInventoryStockTransferRequest
{
    public string TransferNumber { get; set; } = string.Empty;
    public Guid SourceWarehouseId { get; set; }
    public Guid DestinationWarehouseId { get; set; }
    public DateTime TransferDateUtc { get; set; }
    public string CurrencyCode { get; set; } = "AED";

    public List<CreateInventoryStockTransferLineRequest> Lines { get; set; } = [];
}

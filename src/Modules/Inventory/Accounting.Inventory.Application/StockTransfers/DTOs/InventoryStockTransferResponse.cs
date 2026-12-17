
namespace Accounting.Inventory.Application.StockTransfers.DTOs;

public sealed class InventoryStockTransferResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string TransferNumber { get; set; } = string.Empty;
    public Guid SourceWarehouseId { get; set; }
    public Guid DestinationWarehouseId { get; set; }
    public DateTime TransferDateUtc { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public string Status { get; set; } = "Draft";
    public DateTime? PostedAtUtc { get; set; }
    public Guid? PostedByUserId { get; set; }
    public decimal TotalValue { get; set; }
    public List<InventoryStockTransferLineResponse> Lines { get; set; } = [];
}

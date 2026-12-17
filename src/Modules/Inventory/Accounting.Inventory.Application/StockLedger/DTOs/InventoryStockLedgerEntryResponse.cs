
namespace Accounting.Inventory.Application.StockLedger.DTOs;

public class InventoryStockLedgerEntryResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid InventoryItemId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? WarehouseLocationId { get; set; }

    public string TransactionType { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string SourceReference { get; set; } = string.Empty;

    public DateTime TransactionDateUtc { get; set; }
    public decimal QuantityChange { get; set; }
    public decimal UnitCost { get; set; }
    public decimal ValueChange { get; set; }
    public string CurrencyCode { get; set; } = "AED";
}

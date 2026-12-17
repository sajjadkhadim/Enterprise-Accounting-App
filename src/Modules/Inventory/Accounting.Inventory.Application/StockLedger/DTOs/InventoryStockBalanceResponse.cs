
namespace Accounting.Inventory.Application.StockLedger.DTOs;

public class InventoryStockBalanceResponse
{
    public Guid InventoryItemId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? WarehouseLocationId { get; set; }

    public decimal OnHandQuantity { get; set; }

    public string CurrencyCode { get; set; } = "AED";
    public decimal InventoryValue { get; set; }
}

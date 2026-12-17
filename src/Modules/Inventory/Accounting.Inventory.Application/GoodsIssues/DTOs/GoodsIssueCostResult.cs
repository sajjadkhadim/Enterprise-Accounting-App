
namespace Accounting.Inventory.Application.GoodsIssues.DTOs;

public sealed class GoodsIssueCostResult
{
    public Guid InventoryItemId { get; set; }

    public decimal IssuedQuantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal TotalCost { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}

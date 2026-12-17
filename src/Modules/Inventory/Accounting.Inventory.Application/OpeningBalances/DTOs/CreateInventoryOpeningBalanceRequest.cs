namespace Accounting.Inventory.Application.OpeningBalances.DTOs;

public sealed class CreateInventoryOpeningBalanceRequest
{
    public Guid InventoryItemId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? WarehouseLocationId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateTime OpeningDateUtc { get; set; }
    public decimal OpeningQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public string CurrencyCode { get; set; } = "AED";
}

namespace Accounting.Inventory.Application.Valuation.DTOs;

public sealed class InventoryValuationResponse
{
    public Guid Id { get; init; }
    public Guid CompanyId { get; init; }
    public Guid InventoryItemId { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid? WarehouseLocationId { get; init; }

    public string CostingMethod { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = "AED";

    public decimal QuantityOnHand { get; init; }
    public decimal UnitCost { get; init; }
    public decimal TotalValue { get; init; }

    public DateTime ValuationDateUtc { get; init; }
}

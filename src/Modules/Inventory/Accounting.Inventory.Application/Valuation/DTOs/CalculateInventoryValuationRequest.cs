
namespace Accounting.Inventory.Application.Valuation.DTOs;

public sealed class CalculateInventoryValuationRequest
{
    public Guid InventoryItemId { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid? WarehouseLocationId { get; init; }

    public string CostingMethod { get; init; } = "WeightedAverage";
    public string CurrencyCode { get; init; } = "AED";

    public decimal? StandardUnitCost { get; init; }
}

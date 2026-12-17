
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Valuation.Entities;

public sealed class InventoryValuation : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }

    public string CostingMethod { get; private set; } = "WeightedAverage";
    public string CurrencyCode { get; private set; } = "AED";

    public decimal QuantityOnHand { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal TotalValue { get; private set; }

    public DateTime ValuationDateUtc { get; private set; }

    private InventoryValuation() { }

    public InventoryValuation(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        decimal quantityOnHand,
        decimal unitCost,
        string costingMethod,
        DateTime valuationDateUtc,
        string currencyCode = "AED",
        Guid? warehouseLocationId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            inventoryItemId == Guid.Empty ||
            warehouseId == Guid.Empty)
        {
            throw new ArgumentException(
                "Company, inventory item, and warehouse IDs are required.");
        }

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse location ID cannot be empty.");

        if (quantityOnHand < 0)
            throw new ArgumentException(
                "Quantity on hand cannot be negative.");

        if (unitCost < 0)
            throw new ArgumentException(
                "Unit cost cannot be negative.");

        if (costingMethod is not "FIFO"
            and not "WeightedAverage"
            and not "StandardCost")
        {
            throw new ArgumentException(
                "Unsupported inventory costing method.");
        }

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException(
                "Currency code is required.");

        CompanyId = companyId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;

        QuantityOnHand = quantityOnHand;
        UnitCost = unitCost;
        TotalValue = quantityOnHand * unitCost;

        CostingMethod = costingMethod;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        ValuationDateUtc = valuationDateUtc;
    }

    public void UpdateValuation(
        decimal quantityOnHand,
        decimal unitCost,
        DateTime valuationDateUtc)
    {
        if (quantityOnHand < 0)
            throw new ArgumentException(
                "Quantity on hand cannot be negative.");

        if (unitCost < 0)
            throw new ArgumentException(
                "Unit cost cannot be negative.");

        QuantityOnHand = quantityOnHand;
        UnitCost = unitCost;
        TotalValue = quantityOnHand * unitCost;
        ValuationDateUtc = valuationDateUtc;
    }
}

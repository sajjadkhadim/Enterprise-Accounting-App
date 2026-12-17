
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.StockLedger.Entities;

public class InventoryStockLedgerEntry : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }

    public string TransactionType { get; private set; } = string.Empty;
    public string SourceType { get; private set; } = string.Empty;
    public Guid SourceId { get; private set; }
    public string SourceReference { get; private set; } = string.Empty;

    public DateTime TransactionDateUtc { get; private set; }

    // Positive quantity increases stock; negative quantity decreases stock.
    public decimal QuantityChange { get; private set; }

    public decimal UnitCost { get; private set; }
    public decimal ValueChange { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";

    private InventoryStockLedgerEntry()
    {
    }

    public InventoryStockLedgerEntry(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        string transactionType,
        string sourceType,
        Guid sourceId,
        string sourceReference,
        DateTime transactionDateUtc,
        decimal quantityChange,
        decimal unitCost,
        string currencyCode = "AED",
        Guid? warehouseLocationId = null) : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.");

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException("Warehouse location ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(transactionType))
            throw new ArgumentException("Transaction type is required.");

        if (string.IsNullOrWhiteSpace(sourceType))
            throw new ArgumentException("Source type is required.");

        if (sourceId == Guid.Empty)
            throw new ArgumentException("Source ID is required.");

        if (string.IsNullOrWhiteSpace(sourceReference))
            throw new ArgumentException("Source reference is required.");

        if (quantityChange == 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantityChange), "Quantity change cannot be zero.");

        if (unitCost < 0)
            throw new ArgumentOutOfRangeException(nameof(unitCost));

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;
        TransactionType = transactionType.Trim();
        SourceType = sourceType.Trim();
        SourceId = sourceId;
        SourceReference = sourceReference.Trim();
        TransactionDateUtc = transactionDateUtc;
        QuantityChange = quantityChange;
        UnitCost = unitCost;
        ValueChange = quantityChange * unitCost;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
    }
}

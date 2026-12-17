
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.StockTransfers.Entities;

public sealed class InventoryStockTransferLine : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid StockTransferId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid SourceWarehouseId { get; private set; }
    public Guid DestinationWarehouseId { get; private set; }
    public Guid? SourceWarehouseLocationId { get; private set; }
    public Guid? DestinationWarehouseLocationId { get; private set; }
    public decimal TransferQuantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal LineTotal { get; private set; }

    private InventoryStockTransferLine() { }

    public InventoryStockTransferLine(
        Guid tenantId,
        Guid companyId,
        Guid stockTransferId,
        Guid inventoryItemId,
        Guid sourceWarehouseId,
        Guid destinationWarehouseId,
        decimal transferQuantity,
        decimal unitCost,
        Guid? sourceWarehouseLocationId = null,
        Guid? destinationWarehouseLocationId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            stockTransferId == Guid.Empty ||
            inventoryItemId == Guid.Empty ||
            sourceWarehouseId == Guid.Empty ||
            destinationWarehouseId == Guid.Empty)
            throw new ArgumentException("Required IDs cannot be empty.");

        if (sourceWarehouseId == destinationWarehouseId)
            throw new ArgumentException(
                "Source and destination warehouses must be different.");

        if (sourceWarehouseLocationId == Guid.Empty ||
            destinationWarehouseLocationId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse location IDs cannot be empty.");

        if (transferQuantity <= 0)
            throw new ArgumentException(
                "Transfer quantity must be greater than zero.");

        if (unitCost < 0)
            throw new ArgumentException(
                "Unit cost cannot be negative.");

        CompanyId = companyId;
        StockTransferId = stockTransferId;
        InventoryItemId = inventoryItemId;
        SourceWarehouseId = sourceWarehouseId;
        DestinationWarehouseId = destinationWarehouseId;
        SourceWarehouseLocationId = sourceWarehouseLocationId;
        DestinationWarehouseLocationId = destinationWarehouseLocationId;
        TransferQuantity = transferQuantity;
        UnitCost = unitCost;
        LineTotal = transferQuantity * unitCost;
    }
}

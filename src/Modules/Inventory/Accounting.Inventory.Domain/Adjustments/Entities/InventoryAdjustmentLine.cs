
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Adjustments.Entities;

public sealed class InventoryAdjustmentLine : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AdjustmentId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal LineTotal { get; private set; }

    private InventoryAdjustmentLine() { }

    public InventoryAdjustmentLine(
        Guid tenantId,
        Guid companyId,
        Guid adjustmentId,
        Guid inventoryItemId,
        Guid warehouseId,
        decimal quantity,
        decimal unitCost,
        Guid? warehouseLocationId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            adjustmentId == Guid.Empty ||
            inventoryItemId == Guid.Empty ||
            warehouseId == Guid.Empty)
            throw new ArgumentException("Required IDs cannot be empty.");

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse location ID cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException(
                "Adjustment quantity must be greater than zero.");

        if (unitCost < 0)
            throw new ArgumentException(
                "Unit cost cannot be negative.");

        CompanyId = companyId;
        AdjustmentId = adjustmentId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;
        Quantity = quantity;
        UnitCost = unitCost;
        LineTotal = quantity * unitCost;
    }
}

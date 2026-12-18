
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.GoodsReceipts.Entities;

public sealed class GoodsReceiptLine : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid GoodsReceiptId { get; private set; }
    public Guid? PurchaseOrderLineId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }

    public decimal ReceivedQuantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal LineTotal { get; private set; }

    private GoodsReceiptLine() { }

    public GoodsReceiptLine(
        Guid tenantId,
        Guid companyId,
        Guid goodsReceiptId,
        Guid inventoryItemId,
        Guid warehouseId,
        decimal receivedQuantity,
        decimal unitCost,
        Guid? warehouseLocationId = null,
        Guid? purchaseOrderLineId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (goodsReceiptId == Guid.Empty)
            throw new ArgumentException("Goods receipt is required.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse is required.");

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException("Warehouse location cannot be empty.");

        if (receivedQuantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(receivedQuantity), "Received quantity must be positive.");

        if (unitCost < 0)
            throw new ArgumentOutOfRangeException(
                nameof(unitCost), "Unit cost cannot be negative.");

        if (purchaseOrderLineId == Guid.Empty)
            throw new ArgumentException(
                "Purchase order line ID cannot be empty.",
                nameof(purchaseOrderLineId));

        CompanyId = companyId;
        GoodsReceiptId = goodsReceiptId;
        PurchaseOrderLineId = purchaseOrderLineId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;
        ReceivedQuantity = receivedQuantity;
        UnitCost = unitCost;
        LineTotal = receivedQuantity * unitCost;
    }
}

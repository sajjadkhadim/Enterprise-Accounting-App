
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.PurchaseReturns.Entities;

public sealed class PurchaseReturnLine : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public Guid PurchaseReturnId { get; private set; }
    public Guid GoodsReceiptLineId { get; private set; }

    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }

    public decimal ReturnQuantity { get; private set; }
    public decimal UnitCost { get; private set; }

    public decimal LineTotal =>
        decimal.Round(ReturnQuantity * UnitCost, 2);

    private PurchaseReturnLine()
    {
    }

    public PurchaseReturnLine(
        Guid tenantId,
        Guid companyId,
        Guid goodsReceiptLineId,
        Guid inventoryItemId,
        Guid warehouseId,
        decimal returnQuantity,
        decimal unitCost,
        Guid? warehouseLocationId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (goodsReceiptLineId == Guid.Empty)
            throw new ArgumentException(
                "Goods receipt line is required.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException(
                "Inventory item is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse is required.");

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse location cannot be empty.");

        if (returnQuantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(returnQuantity),
                "Return quantity must be positive.");

        if (unitCost < 0)
            throw new ArgumentOutOfRangeException(
                nameof(unitCost),
                "Unit cost cannot be negative.");

        CompanyId = companyId;
        GoodsReceiptLineId = goodsReceiptLineId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;
        ReturnQuantity = decimal.Round(returnQuantity, 4);
        UnitCost = decimal.Round(unitCost, 4);
    }

    internal void SetPurchaseReturnId(Guid purchaseReturnId)
    {
        if (purchaseReturnId == Guid.Empty)
            throw new ArgumentException(
                "Purchase return ID is required.");

        PurchaseReturnId = purchaseReturnId;
    }
}

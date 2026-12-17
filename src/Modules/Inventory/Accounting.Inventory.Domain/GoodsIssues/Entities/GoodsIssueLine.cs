
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.GoodsIssues.Entities;

public class GoodsIssueLine : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid GoodsIssueId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }

    public decimal IssuedQuantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal LineTotal { get; private set; }

    private GoodsIssueLine()
    {
    }

    public GoodsIssueLine(
        Guid tenantId,
        Guid companyId,
        Guid goodsIssueId,
        Guid inventoryItemId,
        Guid warehouseId,
        decimal issuedQuantity,
        decimal unitCost,
        Guid? warehouseLocationId = null) : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (goodsIssueId == Guid.Empty)
            throw new ArgumentException("Goods issue ID is required.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.");

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException("Warehouse location ID cannot be empty.");

        if (issuedQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(issuedQuantity));

        if (unitCost < 0)
            throw new ArgumentOutOfRangeException(nameof(unitCost));

        CompanyId = companyId;
        GoodsIssueId = goodsIssueId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;
        IssuedQuantity = issuedQuantity;
        UnitCost = unitCost;
        LineTotal = issuedQuantity * unitCost;
    }

    public void UpdateCost(decimal unitCost)
    {
        if (unitCost < 0)
            throw new ArgumentOutOfRangeException(nameof(unitCost));

        UnitCost = unitCost;
        LineTotal = IssuedQuantity * unitCost;
    }
}


using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Item.Entities;

public sealed class InventoryItem : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public string ItemCode { get; private set; } = string.Empty;
    public string ItemName { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string UnitOfMeasure { get; private set; } = string.Empty;
    public string ItemType { get; private set; } = "Stock";
    public decimal StandardUnitCost { get; private set; }
    public bool IsActive { get; private set; } = true;


    private InventoryItem()
    {
    }

    public InventoryItem(
        Guid tenantId,
        Guid companyId,
        string itemCode,
        string itemName,
        string unitOfMeasure,
        string itemType = "Stock",
        string? description = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(itemCode))
            throw new ArgumentException("Item code is required.");

        if (string.IsNullOrWhiteSpace(itemName))
            throw new ArgumentException("Item name is required.");

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        if (string.IsNullOrWhiteSpace(itemType))
            throw new ArgumentException("Item type is required.");

        CompanyId = companyId;
        ItemCode = itemCode.Trim();
        ItemName = itemName.Trim();
        UnitOfMeasure = unitOfMeasure.Trim();
        ItemType = itemType.Trim();
        Description = description?.Trim();
    }

    public void UpdateDetails(
        string itemName,
        string unitOfMeasure,
        string itemType,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            throw new ArgumentException("Item name is required.");

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        if (string.IsNullOrWhiteSpace(itemType))
            throw new ArgumentException("Item type is required.");

        ItemName = itemName.Trim();
        UnitOfMeasure = unitOfMeasure.Trim();
        ItemType = itemType.Trim();
        Description = description?.Trim();
    }

    public void UpdateStandardUnitCost(decimal standardUnitCost)
    {
        if (standardUnitCost < 0)
            throw new ArgumentOutOfRangeException(nameof(standardUnitCost));

        StandardUnitCost = standardUnitCost;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

}

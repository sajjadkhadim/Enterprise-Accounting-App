
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Warehouse.Entities;

public sealed class WarehouseLocation : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid WarehouseId { get; private set; }

    public string LocationCode { get; private set; }
    public string LocationName { get; private set; }
    public string? Description { get; private set; }

    public string? Aisle { get; private set; }
    public string? Rack { get; private set; }
    public string? Shelf { get; private set; }
    public string? Bin { get; private set; }

    public bool IsActive { get; private set; }

    private WarehouseLocation() 
    {
        LocationCode = string.Empty;
        LocationName = string.Empty;
    }

    public WarehouseLocation(
        Guid tenantId,
        Guid companyId,
        Guid warehouseId,
        string locationCode,
        string locationName,
        string? description = null,
        string? aisle = null,
        string? rack = null,
        string? shelf = null,
        string? bin = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.");

        if (string.IsNullOrWhiteSpace(locationCode))
            throw new ArgumentException("Location code is required.");

        if (string.IsNullOrWhiteSpace(locationName))
            throw new ArgumentException("Location name is required.");

        CompanyId = companyId;
        WarehouseId = warehouseId;
        LocationCode = locationCode.Trim();
        LocationName = locationName.Trim();
        Description = description?.Trim();
        Aisle = aisle?.Trim();
        Rack = rack?.Trim();
        Shelf = shelf?.Trim();
        Bin = bin?.Trim();
        IsActive = true;
    }

    public void UpdateDetails(
        string locationName,
        string? description,
        string? aisle,
        string? rack,
        string? shelf,
        string? bin)
    {
        if (string.IsNullOrWhiteSpace(locationName))
            throw new ArgumentException("Location name is required.");

        LocationName = locationName.Trim();
        Description = description?.Trim();
        Aisle = aisle?.Trim();
        Rack = rack?.Trim();
        Shelf = shelf?.Trim();
        Bin = bin?.Trim();
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}


using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Warehouse.Entities;

public sealed class Warehouse : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public string WarehouseCode { get; private set; } = string.Empty;
    public string WarehouseName { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Address { get; private set; }
    public string? ContactPerson { get; private set; }
    public string? ContactNumber { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Warehouse()
    {
    }

    public Warehouse(
        Guid tenantId,
        Guid companyId,
        string warehouseCode,
        string warehouseName,
        string? description = null,
        string? address = null,
        string? contactPerson = null,
        string? contactNumber = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(warehouseCode))
            throw new ArgumentException("Warehouse code is required.");

        if (string.IsNullOrWhiteSpace(warehouseName))
            throw new ArgumentException("Warehouse name is required.");

        CompanyId = companyId;
        WarehouseCode = warehouseCode.Trim();
        WarehouseName = warehouseName.Trim();
        Description = description?.Trim();
        Address = address?.Trim();
        ContactPerson = contactPerson?.Trim();
        ContactNumber = contactNumber?.Trim();
    }

    public void UpdateDetails(
        string warehouseName,
        string? description,
        string? address,
        string? contactPerson,
        string? contactNumber)
    {
        if (string.IsNullOrWhiteSpace(warehouseName))
            throw new ArgumentException("Warehouse name is required.");

        WarehouseName = warehouseName.Trim();
        Description = description?.Trim();
        Address = address?.Trim();
        ContactPerson = contactPerson?.Trim();
        ContactNumber = contactNumber?.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}

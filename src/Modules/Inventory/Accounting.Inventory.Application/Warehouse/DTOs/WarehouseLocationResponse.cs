
namespace Accounting.Inventory.Application.Warehouse.DTOs;

public sealed class WarehouseLocationResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid WarehouseId { get; set; }

    public string LocationCode { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Bin { get; set; }

    public bool IsActive { get; set; }
}

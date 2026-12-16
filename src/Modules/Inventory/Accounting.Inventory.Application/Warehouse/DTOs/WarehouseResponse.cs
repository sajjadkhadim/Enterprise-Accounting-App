
namespace Accounting.Inventory.Application.Warehouse.DTOs;

public sealed class WarehouseResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; }
}

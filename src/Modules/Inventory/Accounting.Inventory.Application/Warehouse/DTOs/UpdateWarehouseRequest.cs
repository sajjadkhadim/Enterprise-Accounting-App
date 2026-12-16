
namespace Accounting.Inventory.Application.Warehouse.DTOs;

public sealed class UpdateWarehouseRequest
{
    public string WarehouseName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
}

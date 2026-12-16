
namespace Accounting.Inventory.Application.Item.DTOs;

public sealed class UpdateInventoryItemRequest
{
    public string ItemName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public string ItemType { get; set; } = "Stock";
}

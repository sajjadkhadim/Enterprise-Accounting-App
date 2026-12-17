
namespace Accounting.Inventory.Application.OpeningBalances.DTOs;

public sealed class InventoryOpeningBalanceResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }

    public Guid InventoryItemId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? WarehouseLocationId { get; set; }

    public string ReferenceNumber { get; set; } = string.Empty;
    public DateTime OpeningDateUtc { get; set; }

    public decimal OpeningQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalValue { get; set; }

    public string CurrencyCode { get; set; } = "AED";
    public string Status { get; set; } = "Draft";

    public DateTime? PostedAtUtc { get; set; }
    public Guid? PostedByUserId { get; set; }
    public Guid? JournalEntryId { get; set; }
}

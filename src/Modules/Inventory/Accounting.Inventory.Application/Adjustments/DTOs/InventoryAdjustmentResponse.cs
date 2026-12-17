namespace Accounting.Inventory.Application.Adjustments.DTOs;

public sealed class InventoryAdjustmentResponse
{
    public Guid Id { get; init; }
    public Guid CompanyId { get; init; }
    public string AdjustmentNumber { get; init; } = string.Empty;
    public Guid WarehouseId { get; init; }
    public DateTime AdjustmentDateUtc { get; init; }
    public string AdjustmentType { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = "AED";
    public string Status { get; init; } = string.Empty;
    public DateTime? PostedAtUtc { get; init; }
    public Guid? PostedByUserId { get; init; }
    public Guid? JournalEntryId { get; set; }
    public decimal TotalValue { get; init; }
    public IReadOnlyList<InventoryAdjustmentLineResponse> Lines { get; init; } = [];
}
namespace Accounting.Inventory.Application.Adjustments.DTOs;

public sealed class CreateInventoryAdjustmentRequest
{
    public string AdjustmentNumber { get; init; } = string.Empty;
    public Guid WarehouseId { get; init; }
    public DateTime AdjustmentDateUtc { get; init; }
    public string AdjustmentType { get; init; } = "Increase";
    public string Reason { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = "AED";
    public IReadOnlyList<CreateInventoryAdjustmentLineRequest> Lines { get; init; } = [];
}
namespace Accounting.Inventory.Application.GoodsIssues.DTOs;

public class CreateGoodsIssueRequest
{
    public string IssueNumber { get; set; } = string.Empty;
    public Guid WarehouseId { get; set; }
    public DateTime IssueDateUtc { get; set; }
    public string IssueReason { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public List<CreateGoodsIssueLineRequest> Lines { get; set; } = new();
}
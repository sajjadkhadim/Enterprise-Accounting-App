namespace Accounting.Inventory.Application.GoodsIssues.DTOs;

public class GoodsIssueResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string IssueNumber { get; set; } = string.Empty;
    public Guid WarehouseId { get; set; }
    public DateTime IssueDateUtc { get; set; }
    public string IssueReason { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public string CurrencyCode { get; set; } = "AED";
    public string Status { get; set; } = "Draft";
    public DateTime? PostedAtUtc { get; set; }
    public Guid? PostedByUserId { get; set; }
    public Guid? JournalEntryId { get; set; }
    public decimal TotalValue { get; set; }
    public List<GoodsIssueLineResponse> Lines { get; set; } = new();
}
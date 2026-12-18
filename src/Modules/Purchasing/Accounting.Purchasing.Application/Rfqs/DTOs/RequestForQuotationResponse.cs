namespace Accounting.Purchasing.Application.Rfqs.DTOs;

public sealed class RequestForQuotationResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string RfqNumber { get; set; } = string.Empty;
    public DateTime RfqDateUtc { get; set; }
    public DateTime SubmissionDeadlineUtc { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public List<RequestForQuotationLineResponse> Lines { get; set; } = [];
}
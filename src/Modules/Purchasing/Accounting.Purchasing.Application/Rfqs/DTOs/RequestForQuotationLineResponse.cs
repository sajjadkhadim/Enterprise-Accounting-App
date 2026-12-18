namespace Accounting.Purchasing.Application.Rfqs.DTOs;

public sealed class RequestForQuotationLineResponse
{
    public Guid Id { get; set; }
    public int LineNumber { get; set; }
    public string ItemDescription { get; set; } = string.Empty;
    public string? ItemCode { get; set; }
    public decimal RequestedQuantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public DateTime? RequiredDateUtc { get; set; }
    public string? Specifications { get; set; }
}
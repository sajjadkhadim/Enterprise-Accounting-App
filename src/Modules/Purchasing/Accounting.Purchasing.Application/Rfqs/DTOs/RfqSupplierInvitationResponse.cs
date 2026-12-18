namespace Accounting.Purchasing.Application.Rfqs.DTOs;

public sealed class RfqSupplierInvitationResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid RequestForQuotationId { get; set; }
    public Guid SupplierId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime InvitedAtUtc { get; set; }
    public DateTime? RespondedAtUtc { get; set; }
    public string? ResponseNotes { get; set; }
}
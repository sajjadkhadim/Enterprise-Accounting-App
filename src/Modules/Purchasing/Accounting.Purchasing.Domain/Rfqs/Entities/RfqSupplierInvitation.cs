
using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Rfqs.Enums;

namespace Accounting.Purchasing.Domain.Rfqs.Entities;

public sealed class RfqSupplierInvitation : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid RequestForQuotationId { get; private set; }
    public Guid SupplierId { get; private set; }

    public RfqSupplierInvitationStatus Status { get; private set; }
        = RfqSupplierInvitationStatus.Invited;

    public DateTime InvitedAtUtc { get; private set; }
    public DateTime? RespondedAtUtc { get; private set; }
    public string? ResponseNotes { get; private set; }

    private RfqSupplierInvitation()
    {
    }

    public RfqSupplierInvitation(
        Guid tenantId,
        Guid companyId,
        Guid requestForQuotationId,
        Guid supplierId) : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (requestForQuotationId == Guid.Empty)
            throw new ArgumentException("RFQ is required.");

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier is required.");

        CompanyId = companyId;
        RequestForQuotationId = requestForQuotationId;
        SupplierId = supplierId;
        InvitedAtUtc = DateTime.UtcNow;
    }

    public void Accept(string? notes = null)
    {
        EnsureInvited();

        Status = RfqSupplierInvitationStatus.Accepted;
        RespondedAtUtc = DateTime.UtcNow;
        ResponseNotes = NormalizeNotes(notes);
    }

    public void Decline(string? notes = null)
    {
        EnsureInvited();

        Status = RfqSupplierInvitationStatus.Declined;
        RespondedAtUtc = DateTime.UtcNow;
        ResponseNotes = NormalizeNotes(notes);
    }

    public void MarkQuotationSubmitted()
    {
        if (Status != RfqSupplierInvitationStatus.Invited &&
            Status != RfqSupplierInvitationStatus.Accepted)
        {
            throw new InvalidOperationException(
                "A quotation cannot be submitted for this invitation.");
        }

        Status = RfqSupplierInvitationStatus.QuotationSubmitted;
        RespondedAtUtc ??= DateTime.UtcNow;
    }

    public void Withdraw()
    {
        if (Status == RfqSupplierInvitationStatus.QuotationSubmitted ||
            Status == RfqSupplierInvitationStatus.Withdrawn)
        {
            throw new InvalidOperationException(
                "This invitation cannot be withdrawn.");
        }

        Status = RfqSupplierInvitationStatus.Withdrawn;
    }

    private void EnsureInvited()
    {
        if (Status != RfqSupplierInvitationStatus.Invited)
        {
            throw new InvalidOperationException(
                "Only pending invitations can be accepted or declined.");
        }
    }

    private static string? NormalizeNotes(string? notes)
    {
        return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}

using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public sealed class FixedAssetCipPeriodReopeningRequest : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid PeriodCloseId { get; private set; }

    public Guid RequestedByUserId { get; private set; }
    public DateTime RequestedAtUtc { get; private set; }

    public string Reason { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Pending";

    public Guid? ReviewedByUserId { get; private set; }
    public DateTime? ReviewedAtUtc { get; private set; }
    public string? ReviewComments { get; private set; }

    private FixedAssetCipPeriodReopeningRequest() { }

    public FixedAssetCipPeriodReopeningRequest(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        Guid requestedByUserId,
        string reason)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            periodCloseId == Guid.Empty ||
            requestedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Required identifiers cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "A reopening reason is required.");
        }

        CompanyId = companyId;
        PeriodCloseId = periodCloseId;
        RequestedByUserId = requestedByUserId;
        RequestedAtUtc = DateTime.UtcNow;
        Reason = reason.Trim();
    }

    public void Approve(Guid reviewerUserId, string? comments = null)
    {
        EnsurePending();

        if (reviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (reviewerUserId == RequestedByUserId)
            throw new InvalidOperationException(
                "The requester cannot approve their own reopening request.");

        ReviewedByUserId = reviewerUserId;
        ReviewedAtUtc = DateTime.UtcNow;
        ReviewComments = string.IsNullOrWhiteSpace(comments)
            ? null
            : comments.Trim();

        Status = "Approved";
    }

    public void Reject(Guid reviewerUserId, string comments)
    {
        EnsurePending();

        if (reviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (reviewerUserId == RequestedByUserId)
            throw new InvalidOperationException(
                "The requester cannot reject their own reopening request.");

        if (string.IsNullOrWhiteSpace(comments))
            throw new ArgumentException(
                "Rejection comments are required.");

        ReviewedByUserId = reviewerUserId;
        ReviewedAtUtc = DateTime.UtcNow;
        ReviewComments = comments.Trim();

        Status = "Rejected";
    }

    private void EnsurePending()
    {
        if (Status != "Pending")
        {
            throw new InvalidOperationException(
                "Only pending reopening requests can be reviewed.");
        }
    }
}
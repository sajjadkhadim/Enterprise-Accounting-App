using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipCapitalizationApproval : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid CipProjectId { get; private set; }

    public decimal RequestedAmount { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";

    public Guid RequestedByUserId { get; private set; }
    public DateTime RequestedAtUtc { get; private set; }

    public string Status { get; private set; } = "Pending";

    public Guid? ReviewedByUserId { get; private set; }
    public DateTime? ReviewedAtUtc { get; private set; }
    public string? ReviewComments { get; private set; }
    public Guid? CapitalizedFixedAssetId { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }
    public Guid? CapitalizationJournalEntryId { get; private set; }

    private FixedAssetCipCapitalizationApproval()
    {
    }

    public FixedAssetCipCapitalizationApproval(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        decimal requestedAmount,
        string currencyCode,
        Guid requestedByUserId,
        DateTime requestedAtUtc)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        if (requestedAmount <= 0)
            throw new ArgumentException(
                "Requested amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException(
                "A valid three-character currency code is required.");

        if (requestedByUserId == Guid.Empty)
            throw new ArgumentException("Requesting user ID is required.");

        CompanyId = companyId;
        CipProjectId = cipProjectId;
        RequestedAmount = requestedAmount;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        RequestedByUserId = requestedByUserId;
        RequestedAtUtc = requestedAtUtc;
    }

    public void Approve(
        Guid reviewedByUserId,
        DateTime reviewedAtUtc,
        string? comments = null)
    {
        EnsurePending();

        if (reviewedByUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (reviewedByUserId == RequestedByUserId)
            throw new InvalidOperationException(
                "The requester cannot approve their own capitalization request.");

        ReviewedByUserId = reviewedByUserId;
        ReviewedAtUtc = reviewedAtUtc;
        ReviewComments = comments?.Trim();
        Status = "Approved";
    }

    public void Reject(
        Guid reviewedByUserId,
        DateTime reviewedAtUtc,
        string comments)
    {
        EnsurePending();

        if (reviewedByUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (reviewedByUserId == RequestedByUserId)
            throw new InvalidOperationException(
                "The requester cannot reject their own capitalization request.");

        if (string.IsNullOrWhiteSpace(comments))
            throw new ArgumentException(
                "Rejection comments are required.");

        ReviewedByUserId = reviewedByUserId;
        ReviewedAtUtc = reviewedAtUtc;
        ReviewComments = comments.Trim();
        Status = "Rejected";
    }

    private void EnsurePending()
    {
        if (Status != "Pending")
            throw new InvalidOperationException(
                "Only pending capitalization requests can be reviewed.");
    }

    public void MarkConsumed(
    Guid fixedAssetId,
    Guid journalEntryId,
    DateTime consumedAtUtc)
    {
        if (Status != "Approved")
            throw new InvalidOperationException(
                "Only approved capitalization requests can be consumed.");

        if (CapitalizedFixedAssetId.HasValue)
            throw new InvalidOperationException(
                "This capitalization approval has already been consumed.");

        if (fixedAssetId == Guid.Empty || journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Fixed asset ID and journal entry ID are required.");

        CapitalizedFixedAssetId = fixedAssetId;
        CapitalizationJournalEntryId = journalEntryId;
        ConsumedAtUtc = consumedAtUtc;
    }
}
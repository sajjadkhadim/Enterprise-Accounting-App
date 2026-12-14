
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Impairment.Enums;

namespace Accounting.FixedAssets.Domain.Impairment.Entities;

public sealed class FixedAssetImpairment : TenantEntity
{
    private FixedAssetImpairment() { }

    public FixedAssetImpairment(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        AssetImpairmentType impairmentType,
        DateOnly assessmentDate,
        decimal carryingAmountBefore,
        decimal recoverableAmount,
        string currencyCode,
        string? description)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException("Company, accounting book, and asset IDs are required.");

        if (!Enum.IsDefined(impairmentType))
            throw new ArgumentOutOfRangeException(nameof(impairmentType));

        if (assessmentDate == default)
            throw new ArgumentException("Assessment date is required.");

        if (carryingAmountBefore <= 0)
            throw new ArgumentOutOfRangeException(nameof(carryingAmountBefore));

        if (recoverableAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(recoverableAmount));

        if (recoverableAmount > carryingAmountBefore &&
            impairmentType == AssetImpairmentType.Initial)
            throw new ArgumentException(
                "Recoverable amount cannot exceed carrying amount for an impairment.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (description?.Length > 1000)
            throw new ArgumentException("Description cannot exceed 1000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        ImpairmentType = impairmentType;
        AssessmentDate = assessmentDate;
        CarryingAmountBefore = decimal.Round(carryingAmountBefore, 2);
        RecoverableAmount = decimal.Round(recoverableAmount, 2);

        ImpairmentAmount = impairmentType == AssetImpairmentType.Initial
            ? decimal.Round(CarryingAmountBefore - RecoverableAmount, 2)
            : decimal.Round(RecoverableAmount - CarryingAmountBefore, 2);

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Description = description?.Trim();
        Status = AssetImpairmentStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public AssetImpairmentType ImpairmentType { get; private set; }
    public DateOnly AssessmentDate { get; private set; }

    public decimal CarryingAmountBefore { get; private set; }
    public decimal RecoverableAmount { get; private set; }
    public decimal ImpairmentAmount { get; private set; }

    public string CurrencyCode { get; private set; } = null!;
    public string? Description { get; private set; }

    public AssetImpairmentStatus Status { get; private set; }
    public Guid? JournalEntryId { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }

    public void Submit()
    {
        if (Status != AssetImpairmentStatus.Draft &&
            Status != AssetImpairmentStatus.Rejected)
            throw new InvalidOperationException(
                "Only draft or rejected impairment assessments can be submitted.");

        Status = AssetImpairmentStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
        RejectionReason = null;
        RejectedAtUtc = null;
    }

    public void Approve()
    {
        if (Status != AssetImpairmentStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted impairment assessments can be approved.");

        Status = AssetImpairmentStatus.Approved;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != AssetImpairmentStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted impairment assessments can be rejected.");

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
            throw new ArgumentException("A rejection reason of up to 500 characters is required.");

        RejectionReason = reason.Trim();
        RejectedAtUtc = DateTime.UtcNow;
        Status = AssetImpairmentStatus.Rejected;
    }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated with this impairment.");

        if (Status != AssetImpairmentStatus.Approved)
            throw new InvalidOperationException(
                "Only approved impairment assessments can be associated with a journal.");

        JournalEntryId = journalEntryId;
    }

    public void Post(Guid journalEntryId)
    {
        if (Status != AssetImpairmentStatus.Approved)
            throw new InvalidOperationException(
                "Only approved impairment assessments can be posted.");

        if (JournalEntryId != journalEntryId || journalEntryId == Guid.Empty)
            throw new InvalidOperationException(
                "The journal entry does not match the associated journal.");

        Status = AssetImpairmentStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != AssetImpairmentStatus.Draft &&
            Status != AssetImpairmentStatus.Rejected)
            throw new InvalidOperationException(
                "Only draft or rejected impairment assessments can be cancelled.");

        Status = AssetImpairmentStatus.Cancelled;
    }
}

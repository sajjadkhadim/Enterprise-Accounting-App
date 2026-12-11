
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Domain.Disposal.Entities;

public sealed class FixedAssetDisposal : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public AssetDisposalMethod DisposalMethod { get; private set; }
    public DateOnly DisposalDate { get; private set; }

    public decimal OriginalCost { get; private set; }
    public decimal AccumulatedDepreciation { get; private set; }
    public decimal AccumulatedImpairment { get; private set; }
    public decimal RevaluationAdjustment { get; private set; }
    public decimal NetBookValue { get; private set; }

    public decimal DisposalProceeds { get; private set; }
    public decimal DisposalCosts { get; private set; }
    public decimal GainOrLoss { get; private set; }


    public string CurrencyCode { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public Guid? JournalEntryId { get; private set; }
    public AssetDisposalStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public AssetDisposalScope DisposalScope { get; private set; }
    public decimal DisposalPercentage { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }

    private FixedAssetDisposal()
    {
    }

    public FixedAssetDisposal(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        AssetDisposalMethod disposalMethod,
        AssetDisposalScope disposalScope,
        decimal disposalPercentage,
        DateOnly disposalDate,
        decimal originalCost,
        decimal accumulatedDepreciation,
        decimal accumulatedImpairment,
        decimal revaluationAdjustment,
        decimal disposalProceeds,
        decimal disposalCosts,
        string currencyCode,
        string? description)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        if (!Enum.IsDefined(disposalMethod))
            throw new ArgumentException("Invalid disposal method.");

        if (disposalDate == default)
            throw new ArgumentException("Disposal date is required.");

        if (originalCost <= 0)
            throw new ArgumentException("Original cost must be greater than zero.");

        if (accumulatedDepreciation < 0 ||
            accumulatedDepreciation > originalCost)
            throw new ArgumentException("Invalid accumulated depreciation.");

        if (accumulatedImpairment < 0)
            throw new ArgumentException("Accumulated impairment cannot be negative.");

        if (disposalProceeds < 0)
            throw new ArgumentException("Disposal proceeds cannot be negative.");

        if (disposalCosts < 0)
            throw new ArgumentException("Disposal costs cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (disposalPercentage <= 0 || disposalPercentage > 100)
            throw new ArgumentException(
                "Disposal percentage must be greater than zero and no more than 100.");

        if (!Enum.IsDefined(disposalScope))
            throw new ArgumentException("Invalid disposal scope.");

        if (disposalScope == AssetDisposalScope.Full && disposalPercentage != 100)
            throw new ArgumentException(
                "A full disposal must have a disposal percentage of 100.");

        if (disposalScope == AssetDisposalScope.Partial && disposalPercentage >= 100)
            throw new ArgumentException(
                "A partial disposal percentage must be less than 100.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        DisposalMethod = disposalMethod;
        DisposalScope = disposalScope;
        DisposalPercentage = disposalPercentage;
        DisposalDate = disposalDate;

        var disposalFactor = disposalPercentage / 100m;

        OriginalCost = decimal.Round(originalCost * disposalFactor, 2);
        AccumulatedDepreciation = decimal.Round(accumulatedDepreciation * disposalFactor, 2);
        AccumulatedImpairment = decimal.Round(accumulatedImpairment * disposalFactor, 2);
        RevaluationAdjustment = decimal.Round(revaluationAdjustment * disposalFactor, 2);

        NetBookValue = decimal.Round(
            OriginalCost -
            AccumulatedDepreciation -
            AccumulatedImpairment +
            RevaluationAdjustment,
            2);

        if (NetBookValue < 0)
            throw new ArgumentException("Net book value cannot be negative.");

        DisposalProceeds = decimal.Round(disposalProceeds, 2);
        DisposalCosts = decimal.Round(disposalCosts, 2);
        GainOrLoss = decimal.Round(DisposalProceeds - DisposalCosts - NetBookValue, 2);

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        Status = AssetDisposalStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Submit()
    {
        if (Status != AssetDisposalStatus.Draft &&
            Status != AssetDisposalStatus.Rejected)
            throw new InvalidOperationException(
                "Only draft or rejected disposals can be submitted.");

        if (PostedAtUtc.HasValue)
            throw new InvalidOperationException(
                "A posted disposal cannot be submitted again.");

        Status = AssetDisposalStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
    }

    public void Post(Guid journalEntryId)
    {
        if (Status != AssetDisposalStatus.Approved)
            throw new InvalidOperationException(
                "Only approved disposals can be posted.");

        if (PostedAtUtc.HasValue)
            throw new InvalidOperationException(
                "Disposal has already been posted.");

        if (JournalEntryId is null)
            throw new InvalidOperationException(
                "A journal entry must be associated before posting.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId != journalEntryId)
            throw new InvalidOperationException(
                "Journal entry does not match the associated disposal journal.");

        PostedAtUtc = DateTime.UtcNow;
        Status = AssetDisposalStatus.Posted;
    }

    public void Approve()
    {
        if (Status != AssetDisposalStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted disposals can be approved.");

        Status = AssetDisposalStatus.Approved;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != AssetDisposalStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted disposals can be rejected.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.");

        RejectionReason = reason.Trim();
        Status = AssetDisposalStatus.Rejected;
        RejectedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != AssetDisposalStatus.Draft &&
            Status != AssetDisposalStatus.Rejected)
            throw new InvalidOperationException(
                "Only draft or rejected disposals can be cancelled.");

        if (PostedAtUtc.HasValue)
            throw new InvalidOperationException(
                "A posted disposal cannot be cancelled.");

        Status = AssetDisposalStatus.Cancelled;
    }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (PostedAtUtc.HasValue)
            throw new InvalidOperationException(
                "Cannot change the journal entry after disposal is posted.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated with this disposal.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
    }
}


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
    public decimal GainOrLoss { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }

    private FixedAssetDisposal()
    {
    }

    public FixedAssetDisposal(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        AssetDisposalMethod disposalMethod,
        DateOnly disposalDate,
        decimal originalCost,
        decimal accumulatedDepreciation,
        decimal accumulatedImpairment,
        decimal revaluationAdjustment,
        decimal disposalProceeds,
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

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        DisposalMethod = disposalMethod;
        DisposalDate = disposalDate;

        OriginalCost = decimal.Round(originalCost, 2);
        AccumulatedDepreciation = decimal.Round(accumulatedDepreciation, 2);
        AccumulatedImpairment = decimal.Round(accumulatedImpairment, 2);
        RevaluationAdjustment = decimal.Round(revaluationAdjustment, 2);

        NetBookValue = decimal.Round(
            OriginalCost -
            AccumulatedDepreciation -
            AccumulatedImpairment +
            RevaluationAdjustment,
            2);

        if (NetBookValue < 0)
            throw new ArgumentException("Net book value cannot be negative.");

        DisposalProceeds = decimal.Round(disposalProceeds, 2);
        GainOrLoss = decimal.Round(DisposalProceeds - NetBookValue, 2);

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Post(Guid journalEntryId)
    {
        if (PostedAtUtc.HasValue)
            throw new InvalidOperationException(
                "Disposal has already been posted.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId != journalEntryId)
            throw new InvalidOperationException(
                "Journal entry does not match the associated disposal journal.");

        PostedAtUtc = DateTime.UtcNow;
    }
    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated with this disposal.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
    }
}


using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Domain.Disposal.Entities;

public sealed class FixedAssetDisposal
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public AssetDisposalMethod DisposalMethod { get; private set; }
    public DateOnly DisposalDate { get; private set; }

    public decimal OriginalCost { get; private set; }
    public decimal AccumulatedDepreciation { get; private set; }
    public decimal NetBookValue { get; private set; }
    public decimal DisposalProceeds { get; private set; }

    public decimal GainOrLoss =>
        decimal.Round(DisposalProceeds - NetBookValue, 2);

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
        decimal disposalProceeds,
        string currencyCode,
        string? description = null)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException(
                "Tenant, company, accounting book, and asset IDs are required.");

        if (!Enum.IsDefined(disposalMethod))
            throw new ArgumentOutOfRangeException(nameof(disposalMethod));

        if (disposalDate == default)
            throw new ArgumentException("Disposal date is required.");

        if (originalCost <= 0)
            throw new ArgumentOutOfRangeException(nameof(originalCost));

        if (accumulatedDepreciation < 0 ||
            accumulatedDepreciation > originalCost)
            throw new ArgumentOutOfRangeException(
                nameof(accumulatedDepreciation));

        if (disposalProceeds < 0)
            throw new ArgumentOutOfRangeException(
                nameof(disposalProceeds));

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException(
                "A valid three-character currency code is required.");

        if (description?.Trim().Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;

        DisposalMethod = disposalMethod;
        DisposalDate = disposalDate;

        OriginalCost = decimal.Round(originalCost, 2);
        AccumulatedDepreciation =
            decimal.Round(accumulatedDepreciation, 2);

        NetBookValue = decimal.Round(
            OriginalCost - AccumulatedDepreciation, 2);

        DisposalProceeds = decimal.Round(disposalProceeds, 2);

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
                "This disposal has already been posted.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Journal entry ID is required.");

        JournalEntryId = journalEntryId;
        PostedAtUtc = DateTime.UtcNow;
    }
}

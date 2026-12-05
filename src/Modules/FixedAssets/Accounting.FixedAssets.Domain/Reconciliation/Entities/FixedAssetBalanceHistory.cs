
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Reconciliation.Entities;

public sealed class FixedAssetBalanceHistory : TenantEntity
{
    public Guid FixedAssetId { get; private set; }

    public Guid CompanyId { get; private set; }

    public Guid AccountingBookId { get; private set; }

    public Guid CategoryId { get; private set; }

    public DateOnly EffectiveDate { get; private set; }

    public string MovementType { get; private set; } = string.Empty;

    public decimal AcquisitionCost { get; private set; }

    public decimal AccumulatedDepreciation { get; private set; }

    public decimal AccumulatedImpairment { get; private set; }

    public decimal RevaluationAdjustment { get; private set; }

    public decimal NetBookValue { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public DateTime RecordedAtUtc { get; private set; }

    private FixedAssetBalanceHistory()
    {
    }

    public FixedAssetBalanceHistory(
        Guid tenantId,
        Guid fixedAssetId,
        Guid companyId,
        Guid accountingBookId,
        Guid categoryId,
        DateOnly effectiveDate,
        string movementType,
        decimal acquisitionCost,
        decimal accumulatedDepreciation,
        decimal accumulatedImpairment,
        decimal revaluationAdjustment,
        Guid? journalEntryId,
        string currencyCode)
        : base(tenantId)
    {
        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Category ID is required.");

        if (effectiveDate == default)
            throw new ArgumentException("Effective date is required.");

        if (string.IsNullOrWhiteSpace(movementType))
            throw new ArgumentException("Movement type is required.");

        if (movementType.Trim().Length > 50)
            throw new ArgumentException("Movement type cannot exceed 50 characters.");

        if (acquisitionCost < 0 ||
            accumulatedDepreciation < 0 ||
            accumulatedImpairment < 0)
        {
            throw new ArgumentException("Invalid asset balance values.");
        }

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException("A valid currency code is required.");
        }

        AcquisitionCost = decimal.Round(acquisitionCost, 2);
        AccumulatedDepreciation = decimal.Round(accumulatedDepreciation, 2);
        AccumulatedImpairment = decimal.Round(accumulatedImpairment, 2);
        RevaluationAdjustment = decimal.Round(revaluationAdjustment, 2);

        NetBookValue = decimal.Round(
            AcquisitionCost
            - AccumulatedDepreciation
            - AccumulatedImpairment
            + RevaluationAdjustment,
            2);

        if (NetBookValue < 0)
            throw new ArgumentException("Net book value cannot be negative.");

        FixedAssetId = fixedAssetId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        CategoryId = categoryId;
        EffectiveDate = effectiveDate;
        MovementType = movementType.Trim();
        JournalEntryId = journalEntryId;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        RecordedAtUtc = DateTime.UtcNow;
    }
}

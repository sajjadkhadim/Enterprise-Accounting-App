
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Domain.Depreciation.Entities;

public sealed class FixedAssetDepreciation
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public DateOnly PeriodStartDate { get; private set; }
    public DateOnly PeriodEndDate { get; private set; }

    public decimal DepreciationAmount { get; private set; }
    public decimal AccumulatedDepreciationBefore { get; private set; }
    public decimal AccumulatedDepreciationAfter { get; private set; }
    public decimal? NetBookValueBefore { get; private set; }

    public decimal? UnitsProduced { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public DepreciationEntryStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }
    public DateTime? ReversedAtUtc { get; private set; }

    private FixedAssetDepreciation()
    {
    }

    public FixedAssetDepreciation(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        decimal depreciationAmount,
        decimal accumulatedDepreciationBefore,
        decimal netBookValueBefore,
        decimal? unitsProduced = null)
    {
        ValidateIdentityAndPeriod(
            tenantId, companyId, accountingBookId, fixedAssetId,
            periodStartDate, periodEndDate);

        if (depreciationAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(depreciationAmount));

        if (accumulatedDepreciationBefore < 0)
            throw new ArgumentOutOfRangeException(nameof(accumulatedDepreciationBefore));

        if (netBookValueBefore < 0)
            throw new ArgumentOutOfRangeException(nameof(netBookValueBefore));

        if (unitsProduced.HasValue && unitsProduced.Value <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(unitsProduced),
                "Units produced must be greater than zero.");

        Initialize(
            tenantId, companyId, accountingBookId, fixedAssetId,
            periodStartDate, periodEndDate,
            depreciationAmount, accumulatedDepreciationBefore,
            netBookValueBefore, unitsProduced,
            DepreciationEntryStatus.Draft);
    }

    public static FixedAssetDepreciation CreateNoDepreciation(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        decimal accumulatedDepreciationBefore,
        decimal netBookValueBefore,
        decimal? unitsProduced = null)
    {
        ValidateIdentityAndPeriod(
            tenantId, companyId, accountingBookId, fixedAssetId,
            periodStartDate, periodEndDate);

        if (accumulatedDepreciationBefore < 0)
            throw new ArgumentOutOfRangeException(nameof(accumulatedDepreciationBefore));

        if (netBookValueBefore < 0)
            throw new ArgumentOutOfRangeException(nameof(netBookValueBefore));

        if (unitsProduced < 0)
            throw new ArgumentOutOfRangeException(nameof(unitsProduced));

        var entry = new FixedAssetDepreciation();

        entry.Initialize(
            tenantId, companyId, accountingBookId, fixedAssetId,
            periodStartDate, periodEndDate,
            0m, accumulatedDepreciationBefore,
            netBookValueBefore, unitsProduced,
            DepreciationEntryStatus.NoDepreciation);

        return entry;
    }

    private void Initialize(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        decimal depreciationAmount,
        decimal accumulatedDepreciationBefore,
        decimal netBookValueBefore,
        decimal? unitsProduced,
        DepreciationEntryStatus status)
    {
        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        PeriodStartDate = periodStartDate;
        PeriodEndDate = periodEndDate;

        DepreciationAmount = decimal.Round(depreciationAmount, 2);
        AccumulatedDepreciationBefore =
            decimal.Round(accumulatedDepreciationBefore, 2);

        AccumulatedDepreciationAfter = decimal.Round(
            AccumulatedDepreciationBefore + DepreciationAmount, 2);

        NetBookValueBefore = decimal.Round(netBookValueBefore, 2);

        UnitsProduced = unitsProduced.HasValue
            ? decimal.Round(unitsProduced.Value, 4)
            : null;

        Status = status;
        CreatedAtUtc = DateTime.UtcNow;
    }

    private static void ValidateIdentityAndPeriod(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException(
                "Tenant, company, accounting book, and asset IDs are required.");

        if (periodStartDate == default ||
            periodEndDate < periodStartDate)
            throw new ArgumentException("The depreciation period is invalid.");
    }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (Status != DepreciationEntryStatus.Draft)
            throw new InvalidOperationException(
                "Only draft depreciation entries can be associated with a journal.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated with this depreciation.");

        JournalEntryId = journalEntryId;
    }

    public void Post(Guid journalEntryId)
    {
        if (Status != DepreciationEntryStatus.Draft)
            throw new InvalidOperationException(
                "Only draft depreciation entries can be posted.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId != journalEntryId)
            throw new InvalidOperationException(
                "The journal entry does not match the associated journal.");

        Status = DepreciationEntryStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
    }

    public void MarkNoDepreciationCompleted()
    {
        if (Status != DepreciationEntryStatus.NoDepreciation)
            throw new InvalidOperationException(
                "Only no-depreciation entries can be completed.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A no-depreciation entry cannot have a journal.");

        PostedAtUtc = DateTime.UtcNow;
    }

    public void Reverse()
    {
        if (Status != DepreciationEntryStatus.Posted)
            throw new InvalidOperationException(
                "Only posted depreciation entries can be reversed.");

        Status = DepreciationEntryStatus.Reversed;
        ReversedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != DepreciationEntryStatus.Draft)
            throw new InvalidOperationException(
                "Only draft depreciation entries can be cancelled.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "Depreciation with an associated journal cannot be cancelled directly.");

        Status = DepreciationEntryStatus.Cancelled;
    }
}

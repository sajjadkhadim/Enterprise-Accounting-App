using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Domain.Leases.Entities;

public sealed class FixedAssetLeaseModification : TenantEntity
{
    private FixedAssetLeaseModification()
    {
    }

    public FixedAssetLeaseModification(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        LeaseModificationType modificationType,
        DateOnly effectiveDate,
        string description,
        decimal liabilityBefore,
        decimal liabilityAfter,
        decimal rightOfUseAssetAdjustment,
        string currencyCode)
        : base(tenantId)
    {
        if (companyId == Guid.Empty || accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty)
            throw new ArgumentException("Company, accounting book, and lease are required.");

        if (!Enum.IsDefined(modificationType))
            throw new ArgumentOutOfRangeException(nameof(modificationType));

        if (effectiveDate == default)
            throw new ArgumentException("Modification effective date is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Modification description is required.");

        if (liabilityBefore < 0 || liabilityAfter < 0)
            throw new ArgumentException("Lease liability cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A three-character currency code is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        LeaseId = leaseId;
        ModificationType = modificationType;
        EffectiveDate = effectiveDate;
        Description = description.Trim();
        LiabilityBefore = Round(liabilityBefore);
        LiabilityAfter = Round(liabilityAfter);
        RightOfUseAssetAdjustment = Round(rightOfUseAssetAdjustment);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid LeaseId { get; private set; }

    public LeaseModificationType ModificationType { get; private set; }
    public DateOnly EffectiveDate { get; private set; }
    public string Description { get; private set; } = string.Empty;

    public decimal LiabilityBefore { get; private set; }
    public decimal LiabilityAfter { get; private set; }
    public decimal RightOfUseAssetAdjustment { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public Guid? JournalEntryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ModificationDate { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry is required.", nameof(journalEntryId));

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException("A journal entry is already associated.");

        JournalEntryId = journalEntryId;
    }

    public void MarkApproved()
    {
        if (ApprovedAtUtc.HasValue)
            throw new InvalidOperationException("Modification is already approved.");

        if (!JournalEntryId.HasValue)
            throw new InvalidOperationException("A journal entry must be associated before approval.");

        ApprovedAtUtc = DateTime.UtcNow;
    }

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
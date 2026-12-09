using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceRenewalHistory : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid OriginalPolicyId { get; private set; }
    public Guid RenewedPolicyId { get; private set; }

    public string OriginalPolicyNumber { get; private set; } = null!;
    public string RenewedPolicyNumber { get; private set; } = null!;

    public DateOnly OriginalStartDate { get; private set; }
    public DateOnly OriginalEndDate { get; private set; }
    public DateOnly RenewedStartDate { get; private set; }
    public DateOnly RenewedEndDate { get; private set; }

    public decimal PreviousCoverageAmount { get; private set; }
    public decimal NewCoverageAmount { get; private set; }

    public decimal PreviousPremiumAmount { get; private set; }
    public decimal NewPremiumAmount { get; private set; }

    public string CurrencyCode { get; private set; } = null!;

    public Guid RenewedByUserId { get; private set; }
    public DateTime RenewedAtUtc { get; private set; }

    private FixedAssetInsuranceRenewalHistory() { }

    public FixedAssetInsuranceRenewalHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid originalPolicyId,
        Guid renewedPolicyId,
        string originalPolicyNumber,
        string renewedPolicyNumber,
        DateOnly originalStartDate,
        DateOnly originalEndDate,
        DateOnly renewedStartDate,
        DateOnly renewedEndDate,
        decimal previousCoverageAmount,
        decimal newCoverageAmount,
        decimal previousPremiumAmount,
        decimal newPremiumAmount,
        string currencyCode,
        Guid renewedByUserId) : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            originalPolicyId == Guid.Empty ||
            renewedPolicyId == Guid.Empty ||
            renewedByUserId == Guid.Empty)
            throw new ArgumentException("Required identifiers cannot be empty.");

        if (originalPolicyId == renewedPolicyId)
            throw new ArgumentException("Original and renewed policies must be different.");

        if (previousCoverageAmount <= 0 || newCoverageAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(newCoverageAmount));

        if (previousPremiumAmount < 0 || newPremiumAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(newPremiumAmount));

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain three characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        OriginalPolicyId = originalPolicyId;
        RenewedPolicyId = renewedPolicyId;
        OriginalPolicyNumber = originalPolicyNumber;
        RenewedPolicyNumber = renewedPolicyNumber;
        OriginalStartDate = originalStartDate;
        OriginalEndDate = originalEndDate;
        RenewedStartDate = renewedStartDate;
        RenewedEndDate = renewedEndDate;
        PreviousCoverageAmount = previousCoverageAmount;
        NewCoverageAmount = newCoverageAmount;
        PreviousPremiumAmount = previousPremiumAmount;
        NewPremiumAmount = newPremiumAmount;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        RenewedByUserId = renewedByUserId;
        RenewedAtUtc = DateTime.UtcNow;
    }
}
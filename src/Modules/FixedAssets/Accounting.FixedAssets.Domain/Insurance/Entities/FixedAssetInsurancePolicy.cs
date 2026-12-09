
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsurancePolicy : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public string PolicyNumber { get; private set; } = string.Empty;
    public string InsurerName { get; private set; } = string.Empty;
    public string? InsurerContact { get; private set; }

    public InsuranceCoverageType CoverageType { get; private set; }
    public InsurancePolicyStatus Status { get; private set; }

    public DateOnly PolicyStartDate { get; private set; }
    public DateOnly PolicyEndDate { get; private set; }

    public decimal CoverageAmount { get; private set; }
    public decimal PremiumAmount { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private FixedAssetInsurancePolicy()
    {
    }

    public FixedAssetInsurancePolicy(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string policyNumber,
        string insurerName,
        string? insurerContact,
        InsuranceCoverageType coverageType,
        DateOnly policyStartDate,
        DateOnly policyEndDate,
        decimal coverageAmount,
        decimal premiumAmount,
        string currencyCode,
        string? description)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID cannot be empty.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID cannot be empty.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;

        SetPolicyNumber(policyNumber);
        SetInsurerName(insurerName);

        InsurerContact = NormalizeOptional(insurerContact, 200);

        if (!Enum.IsDefined(coverageType))
            throw new ArgumentException("Invalid insurance coverage type.");

        if (policyStartDate == default || policyEndDate < policyStartDate)
            throw new ArgumentException("Invalid insurance policy date range.");

        if (coverageAmount <= 0)
            throw new ArgumentException("Coverage amount must be greater than zero.");

        if (premiumAmount < 0)
            throw new ArgumentException("Premium amount cannot be negative.");

        CoverageType = coverageType;
        PolicyStartDate = policyStartDate;
        PolicyEndDate = policyEndDate;
        CoverageAmount = decimal.Round(coverageAmount, 2);
        PremiumAmount = decimal.Round(premiumAmount, 2);

        CurrencyCode = NormalizeCurrency(currencyCode);
        Description = NormalizeOptional(description, 1000);

        Status = InsurancePolicyStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (Status != InsurancePolicyStatus.Draft)
            throw new InvalidOperationException("Only draft policies can be activated.");

        if (DateOnly.FromDateTime(DateTime.UtcNow) > PolicyEndDate)
            throw new InvalidOperationException("An expired policy cannot be activated.");

        Status = InsurancePolicyStatus.Active;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != InsurancePolicyStatus.Active &&
            Status != InsurancePolicyStatus.Draft)
            throw new InvalidOperationException("Only draft or active policies can be cancelled.");

        Status = InsurancePolicyStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsExpired(DateOnly currentDate)
    {
        if (Status != InsurancePolicyStatus.Active)
            throw new InvalidOperationException("Only active policies can expire.");

        if (currentDate <= PolicyEndDate)
            throw new InvalidOperationException("Policy end date has not been reached.");

        Status = InsurancePolicyStatus.Expired;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string insurerName,
        string? insurerContact,
        InsuranceCoverageType coverageType,
        DateOnly policyStartDate,
        DateOnly policyEndDate,
        decimal coverageAmount,
        decimal premiumAmount,
        string? description)
    {
        if (Status != InsurancePolicyStatus.Draft)
            throw new InvalidOperationException("Only draft policies can be updated.");

        SetInsurerName(insurerName);

        if (!Enum.IsDefined(coverageType))
            throw new ArgumentException("Invalid insurance coverage type.");

        if (policyStartDate == default || policyEndDate < policyStartDate)
            throw new ArgumentException("Invalid insurance policy date range.");

        if (coverageAmount <= 0 || premiumAmount < 0)
            throw new ArgumentException("Invalid insurance amounts.");

        InsurerContact = NormalizeOptional(insurerContact, 200);
        CoverageType = coverageType;
        PolicyStartDate = policyStartDate;
        PolicyEndDate = policyEndDate;
        CoverageAmount = decimal.Round(coverageAmount, 2);
        PremiumAmount = decimal.Round(premiumAmount, 2);
        Description = NormalizeOptional(description, 1000);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void SetPolicyNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Policy number is required.");

        value = value.Trim().ToUpperInvariant();

        if (value.Length > 50)
            throw new ArgumentException("Policy number cannot exceed 50 characters.");

        PolicyNumber = value;
    }

    private void SetInsurerName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Insurer name is required.");

        value = value.Trim();

        if (value.Length > 200)
            throw new ArgumentException("Insurer name cannot exceed 200 characters.");

        InsurerName = value;
    }

    public void MarkAsRenewed()
    {
        if (Status != InsurancePolicyStatus.Active &&
            Status != InsurancePolicyStatus.Expired)
        {
            throw new InvalidOperationException(
                "Only active or expired policies can be marked as renewed.");
        }

        Status = InsurancePolicyStatus.Renewed;
        UpdatedAtUtc = DateTime.UtcNow;
    }
    private static string NormalizeCurrency(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Currency code is required.");

        value = value.Trim().ToUpperInvariant();

        if (value.Length != 3)
            throw new ArgumentException("Currency code must contain exactly three characters.");

        return value;
    }

    private static string? NormalizeOptional(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException($"Value cannot exceed {maxLength} characters.");

        return value;
    }
}

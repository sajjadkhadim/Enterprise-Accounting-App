using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Depreciation.Entities;

public sealed class FixedAssetDepreciationVarianceSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public decimal WarningThresholdPercentage { get; private set; }
    public decimal CriticalThresholdPercentage { get; private set; }

    public decimal WarningThresholdAmount { get; private set; }
    public decimal CriticalThresholdAmount { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private FixedAssetDepreciationVarianceSettings()
    {
    }

    public FixedAssetDepreciationVarianceSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        decimal warningThresholdPercentage,
        decimal criticalThresholdPercentage,
        decimal warningThresholdAmount,
        decimal criticalThresholdAmount)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;

        UpdateThresholds(
            warningThresholdPercentage,
            criticalThresholdPercentage,
            warningThresholdAmount,
            criticalThresholdAmount);

        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateThresholds(
        decimal warningThresholdPercentage,
        decimal criticalThresholdPercentage,
        decimal warningThresholdAmount,
        decimal criticalThresholdAmount)
    {
        if (warningThresholdPercentage < 0 ||
            criticalThresholdPercentage <= warningThresholdPercentage)
            throw new ArgumentException(
                "Critical percentage must be greater than or equal to a positive warning threshold.");

        if (warningThresholdAmount < 0 ||
            criticalThresholdAmount < warningThresholdAmount)
            throw new ArgumentException(
                "Critical amount must be greater than or equal to the warning amount.");

        WarningThresholdPercentage = warningThresholdPercentage;
        CriticalThresholdPercentage = criticalThresholdPercentage;
        WarningThresholdAmount = warningThresholdAmount;
        CriticalThresholdAmount = criticalThresholdAmount;

        UpdatedAtUtc = DateTime.UtcNow;
    }
}
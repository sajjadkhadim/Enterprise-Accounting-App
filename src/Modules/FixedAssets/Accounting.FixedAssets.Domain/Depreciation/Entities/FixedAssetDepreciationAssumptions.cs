
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Domain.Depreciation.Entities;

public sealed class FixedAssetDepreciationAssumptions
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public DateOnly EffectiveFromDate { get; private set; }
    public DateOnly? EffectiveToDate { get; private set; }

    public decimal AcquisitionCost { get; private set; }
    public decimal ResidualValue { get; private set; }
    public DepreciationMethod DepreciationMethod { get; private set; }
    public DepreciationFrequency DepreciationFrequency { get; private set; }
    public int UsefulLifeMonths { get; private set; }
    public decimal? EstimatedTotalUnits { get; private set; }
    public string? ProductionUnitOfMeasure { get; private set; }

    public DepreciationAssumptionChangeReason ChangeReason { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private FixedAssetDepreciationAssumptions()
    {
    }

    public FixedAssetDepreciationAssumptions(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly effectiveFromDate,
        decimal acquisitionCost,
        decimal residualValue,
        DepreciationMethod depreciationMethod,
        DepreciationFrequency depreciationFrequency,
        int usefulLifeMonths,
        decimal? estimatedTotalUnits = null,
        string? productionUnitOfMeasure = null,
        DepreciationAssumptionChangeReason changeReason =
            DepreciationAssumptionChangeReason.ChangeInEstimate)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException("All entity identifiers are required.");

        if (effectiveFromDate == default)
            throw new ArgumentException("Effective date is required.");

        if (acquisitionCost <= 0 ||
            residualValue < 0 ||
            residualValue >= acquisitionCost)
            throw new ArgumentException("Invalid acquisition cost or residual value.");

        if (!Enum.IsDefined(depreciationMethod) ||
            !Enum.IsDefined(depreciationFrequency) ||
            !Enum.IsDefined(changeReason))
            throw new ArgumentException("Invalid depreciation configuration or change reason.");

        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(usefulLifeMonths));

        if (depreciationMethod == DepreciationMethod.UnitsOfProduction &&
            (!estimatedTotalUnits.HasValue || estimatedTotalUnits.Value <= 0))
            throw new ArgumentException("Estimated total units are required.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        EffectiveFromDate = effectiveFromDate;
        AcquisitionCost = decimal.Round(acquisitionCost, 2);
        ResidualValue = decimal.Round(residualValue, 2);
        DepreciationMethod = depreciationMethod;
        DepreciationFrequency = depreciationFrequency;
        UsefulLifeMonths = usefulLifeMonths;
        EstimatedTotalUnits = estimatedTotalUnits;
        ProductionUnitOfMeasure = string.IsNullOrWhiteSpace(productionUnitOfMeasure)
            ? null
            : productionUnitOfMeasure.Trim();
        ChangeReason = changeReason;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Close(DateOnly effectiveToDate)
    {
        if (EffectiveToDate.HasValue)
            throw new InvalidOperationException("This assumptions record is already closed.");

        if (effectiveToDate < EffectiveFromDate)
            throw new ArgumentException("Closing date cannot precede the effective date.");

        EffectiveToDate = effectiveToDate;
    }
}

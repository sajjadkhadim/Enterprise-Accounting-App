
namespace Accounting.FixedAssets.Domain.Categories.Entities;

using Accounting.FixedAssets.Domain.Assets.Enums;

public sealed class FixedAssetCategoryMeasurementHistory
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetCategoryId { get; private set; }

    public FixedAssetMeasurementModel MeasurementModel { get; private set; }

    public DateOnly EffectiveFromDate { get; private set; }
    public DateOnly? EffectiveToDate { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private FixedAssetCategoryMeasurementHistory()
    {
    }

    public FixedAssetCategoryMeasurementHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetCategoryId,
        FixedAssetMeasurementModel measurementModel,
        DateOnly effectiveFromDate)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetCategoryId == Guid.Empty)
            throw new ArgumentException("Fixed asset category ID is required.");

        if (!Enum.IsDefined(measurementModel))
            throw new ArgumentOutOfRangeException(nameof(measurementModel));

        if (effectiveFromDate == DateOnly.MinValue)
            throw new ArgumentOutOfRangeException(nameof(effectiveFromDate));

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetCategoryId = fixedAssetCategoryId;
        MeasurementModel = measurementModel;
        EffectiveFromDate = effectiveFromDate;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Close(DateOnly effectiveToDate)
    {
        if (EffectiveToDate.HasValue)
            throw new InvalidOperationException(
                "This measurement history record is already closed.");

        if (effectiveToDate < EffectiveFromDate)
            throw new ArgumentOutOfRangeException(nameof(effectiveToDate));

        EffectiveToDate = effectiveToDate;
    }
}

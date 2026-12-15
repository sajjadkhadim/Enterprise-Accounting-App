
namespace Accounting.FixedAssets.Domain.Categories.Entities;

using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

public sealed class FixedAssetCategory
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public Guid AssetAccountId { get; private set; }
    public Guid ConstructionInProgressAccountId { get; private set; }
    public Guid AccumulatedDepreciationAccountId { get; private set; }
    public Guid DepreciationExpenseAccountId { get; private set; }

    public DepreciationMethod DefaultDepreciationMethod { get; private set; }
    public int DefaultUsefulLifeMonths { get; private set; }
    public decimal DefaultResidualValuePercentage { get; private set; }

    public bool IsActive { get; private set; }
    public FixedAssetMeasurementModel MeasurementModel { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private FixedAssetCategory()
    {
    }

    public FixedAssetCategory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string code,
        string name,
        Guid assetAccountId,
        Guid constructionInProgressAccountId,
        Guid accumulatedDepreciationAccountId,
        Guid depreciationExpenseAccountId,
        DepreciationMethod defaultDepreciationMethod,
        int defaultUsefulLifeMonths,
        decimal defaultResidualValuePercentage,
        string? description = null,
        FixedAssetMeasurementModel measurementModel =
            FixedAssetMeasurementModel.CostModel)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (assetAccountId == Guid.Empty ||
            constructionInProgressAccountId == Guid.Empty ||
            accumulatedDepreciationAccountId == Guid.Empty ||
            depreciationExpenseAccountId == Guid.Empty)
            throw new ArgumentException(
                "All fixed asset GL account IDs are required.");

        if (assetAccountId == constructionInProgressAccountId ||
            assetAccountId == accumulatedDepreciationAccountId ||
            assetAccountId == depreciationExpenseAccountId ||
            constructionInProgressAccountId == accumulatedDepreciationAccountId ||
            constructionInProgressAccountId == depreciationExpenseAccountId ||
            accumulatedDepreciationAccountId == depreciationExpenseAccountId)
            throw new ArgumentException(
                "Fixed asset GL accounts must be different.");

        if (!Enum.IsDefined(defaultDepreciationMethod))
            throw new ArgumentOutOfRangeException(
                nameof(defaultDepreciationMethod));

        if (defaultUsefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(defaultUsefulLifeMonths));

        if (defaultResidualValuePercentage < 0 ||
            defaultResidualValuePercentage > 100)
            throw new ArgumentOutOfRangeException(
                nameof(defaultResidualValuePercentage));

        if (!Enum.IsDefined(measurementModel))
            throw new ArgumentOutOfRangeException(nameof(measurementModel));

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;

        Code = NormalizeCode(code);
        Name = NormalizeName(name);
        Description = NormalizeDescription(description);

        AssetAccountId = assetAccountId;
        ConstructionInProgressAccountId = constructionInProgressAccountId;
        AccumulatedDepreciationAccountId = accumulatedDepreciationAccountId;
        DepreciationExpenseAccountId = depreciationExpenseAccountId;

        DefaultDepreciationMethod = defaultDepreciationMethod;
        DefaultUsefulLifeMonths = defaultUsefulLifeMonths;
        DefaultResidualValuePercentage = defaultResidualValuePercentage;

        IsActive = true;
        MeasurementModel = measurementModel;
        CreatedAtUtc = DateTime.UtcNow;
    }


    public void UpdateDetails(
        string name,
        string? description,
        int usefulLifeMonths,
        decimal residualValuePercentage,
        FixedAssetMeasurementModel? measurementModel = null)
    {
        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(usefulLifeMonths));

        if (residualValuePercentage < 0 ||
            residualValuePercentage > 100)
            throw new ArgumentOutOfRangeException(
                nameof(residualValuePercentage));

        if (measurementModel.HasValue &&
            !Enum.IsDefined(measurementModel.Value))
            throw new ArgumentOutOfRangeException(nameof(measurementModel));

        Name = NormalizeName(name);
        Description = NormalizeDescription(description);
        DefaultUsefulLifeMonths = usefulLifeMonths;
        DefaultResidualValuePercentage = residualValuePercentage;

        if (measurementModel.HasValue)
            MeasurementModel = measurementModel.Value;

        UpdatedAtUtc = DateTime.UtcNow;
    }


    public void ChangeDefaultDepreciationMethod(DepreciationMethod method)
    {
        if (!Enum.IsDefined(method))
            throw new ArgumentOutOfRangeException(nameof(method));

        DefaultDepreciationMethod = method;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangeMeasurementModel(FixedAssetMeasurementModel model)
    {
        if (!Enum.IsDefined(model))
            throw new ArgumentOutOfRangeException(nameof(model));

        MeasurementModel = model;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangeAccounts(
    Guid assetAccountId,
    Guid constructionInProgressAccountId,
    Guid accumulatedDepreciationAccountId,
    Guid depreciationExpenseAccountId)
    {
        if (assetAccountId == Guid.Empty ||
            constructionInProgressAccountId == Guid.Empty ||
            accumulatedDepreciationAccountId == Guid.Empty ||
            depreciationExpenseAccountId == Guid.Empty)
            throw new ArgumentException(
                "All fixed asset GL account IDs are required.");

        if (assetAccountId == constructionInProgressAccountId ||
            assetAccountId == accumulatedDepreciationAccountId ||
            assetAccountId == depreciationExpenseAccountId ||
            constructionInProgressAccountId == accumulatedDepreciationAccountId ||
            constructionInProgressAccountId == depreciationExpenseAccountId ||
            accumulatedDepreciationAccountId == depreciationExpenseAccountId)
            throw new ArgumentException(
                "Fixed asset GL accounts must be different.");

        AssetAccountId = assetAccountId;
        ConstructionInProgressAccountId = constructionInProgressAccountId;
        AccumulatedDepreciationAccountId = accumulatedDepreciationAccountId;
        DepreciationExpenseAccountId = depreciationExpenseAccountId;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string NormalizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Category code is required.");

        var normalized = code.Trim().ToUpperInvariant();

        if (normalized.Length > 30)
            throw new ArgumentException(
                "Category code cannot exceed 30 characters.");

        return normalized;
    }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        var normalized = name.Trim();

        if (normalized.Length > 150)
            throw new ArgumentException(
                "Category name cannot exceed 150 characters.");

        return normalized;
    }

    private static string? NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return null;

        var normalized = description.Trim();

        if (normalized.Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.");

        return normalized;
    }
}

using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Domain.Assets.Entities;

public sealed class FixedAsset
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid CategoryId { get; private set; }

    public string AssetCode { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? SerialNumber { get; private set; }

    public AssetAcquisitionType AcquisitionType { get; private set; }
    public DateOnly AcquisitionDate { get; private set; }
    public DateOnly? CapitalizationDate { get; private set; }

    public decimal AcquisitionCost { get; private set; }
    public decimal ResidualValue { get; private set; }
    public decimal AccumulatedDepreciation { get; private set; }
    public Guid? AcquisitionJournalEntryId { get; private set; }

    public decimal RevaluationAdjustment { get; private set; }
    public decimal AccumulatedImpairment { get; private set; }
    public decimal RevaluationSurplusBalance { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public DepreciationMethod DepreciationMethod { get; private set; }
    public DepreciationFrequency DepreciationFrequency { get; private set; }
    public int UsefulLifeMonths { get; private set; }

    public decimal? EstimatedTotalUnits { get; private set; }
    public string? ProductionUnitOfMeasure { get; private set; }

    public FixedAssetStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public decimal NetBookValue =>
        decimal.Round(
            AcquisitionCost
            - AccumulatedDepreciation
            - AccumulatedImpairment
            + RevaluationAdjustment,
            2);

    public decimal DepreciableAmount =>
        decimal.Round(
            AcquisitionCost + RevaluationAdjustment - ResidualValue,
            2);

    private FixedAsset()
    {
    }

    public FixedAsset(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid categoryId,
        string assetCode,
        string name,
        AssetAcquisitionType acquisitionType,
        DateOnly acquisitionDate,
        decimal acquisitionCost,
        decimal residualValue,
        string currencyCode,
        DepreciationMethod depreciationMethod,
        DepreciationFrequency depreciationFrequency,
        int usefulLifeMonths,
        string? description = null,
        string? serialNumber = null)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Category ID is required.");

        if (!Enum.IsDefined(acquisitionType))
            throw new ArgumentOutOfRangeException(nameof(acquisitionType));

        if (!Enum.IsDefined(depreciationMethod))
            throw new ArgumentOutOfRangeException(nameof(depreciationMethod));

        if (!Enum.IsDefined(depreciationFrequency))
            throw new ArgumentOutOfRangeException(nameof(depreciationFrequency));

        if (acquisitionDate == default)
            throw new ArgumentException("Acquisition date is required.");

        if (acquisitionCost <= 0)
            throw new ArgumentOutOfRangeException(nameof(acquisitionCost));

        if (residualValue < 0 || residualValue > acquisitionCost)
            throw new ArgumentOutOfRangeException(nameof(residualValue));

        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(usefulLifeMonths));

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        CategoryId = categoryId;

        AssetCode = NormalizeRequired(assetCode, 50, nameof(assetCode))
            .ToUpperInvariant();

        Name = NormalizeRequired(name, 200, nameof(name));
        Description = NormalizeOptional(description, 1000);
        SerialNumber = NormalizeOptional(serialNumber, 100);

        AcquisitionType = acquisitionType;
        AcquisitionDate = acquisitionDate;

        AcquisitionCost = decimal.Round(acquisitionCost, 2);
        ResidualValue = decimal.Round(residualValue, 2);
        AccumulatedDepreciation = 0;

        RevaluationAdjustment = 0;
        AccumulatedImpairment = 0;
        RevaluationSurplusBalance = 0;

        CurrencyCode = NormalizeCurrency(currencyCode);

        DepreciationMethod = depreciationMethod;
        DepreciationFrequency = depreciationFrequency;
        UsefulLifeMonths = usefulLifeMonths;

        Status = FixedAssetStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void ConfigureProductionCapacity(
        decimal estimatedTotalUnits,
        string productionUnitOfMeasure)
    {
        if (DepreciationMethod != DepreciationMethod.UnitsOfProduction)
            throw new InvalidOperationException(
                "Production capacity can only be configured for Units of Production assets.");

        if (Status != FixedAssetStatus.Draft)
            throw new InvalidOperationException(
                "Production capacity can only be configured for draft assets.");

        if (estimatedTotalUnits <= 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedTotalUnits));

        EstimatedTotalUnits = decimal.Round(estimatedTotalUnits, 4);

        ProductionUnitOfMeasure = NormalizeRequired(
            productionUnitOfMeasure,
            30,
            nameof(productionUnitOfMeasure));

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDepreciationSettings(
        decimal residualValue,
        DepreciationMethod depreciationMethod,
        DepreciationFrequency depreciationFrequency,
        int usefulLifeMonths,
        decimal? estimatedTotalUnits,
        string? productionUnitOfMeasure)
    {
        EnsureCapitalized();

        if (!Enum.IsDefined(depreciationMethod))
            throw new ArgumentOutOfRangeException(nameof(depreciationMethod));

        if (!Enum.IsDefined(depreciationFrequency))
            throw new ArgumentOutOfRangeException(nameof(depreciationFrequency));

        if (residualValue < 0 || residualValue >= NetBookValue)
            throw new ArgumentOutOfRangeException(
                nameof(residualValue),
                "Residual value must be non-negative and less than the current carrying amount.");

        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(usefulLifeMonths));

        if (depreciationMethod == DepreciationMethod.UnitsOfProduction)
        {
            if (!estimatedTotalUnits.HasValue ||
                estimatedTotalUnits.Value <= 0)
            {
                throw new ArgumentException(
                    "Estimated total units must be provided and greater than zero.",
                    nameof(estimatedTotalUnits));
            }

            if (string.IsNullOrWhiteSpace(productionUnitOfMeasure))
                throw new ArgumentException(
                    "Production unit of measure is required.",
                    nameof(productionUnitOfMeasure));
        }

        ResidualValue = decimal.Round(residualValue, 2);
        DepreciationMethod = depreciationMethod;
        DepreciationFrequency = depreciationFrequency;
        UsefulLifeMonths = usefulLifeMonths;

        if (depreciationMethod == DepreciationMethod.UnitsOfProduction)
        {
            EstimatedTotalUnits = decimal.Round(
                estimatedTotalUnits!.Value, 4);

            ProductionUnitOfMeasure = NormalizeRequired(
                productionUnitOfMeasure!,
                30,
                nameof(productionUnitOfMeasure));
        }
        else
        {
            EstimatedTotalUnits = null;
            ProductionUnitOfMeasure = null;
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Capitalize(DateOnly capitalizationDate)
    {
        if (Status != FixedAssetStatus.Draft)
            throw new InvalidOperationException(
                "Only draft assets can be capitalized.");

        if (capitalizationDate == default ||
            capitalizationDate < AcquisitionDate)
            throw new ArgumentException(
                "Capitalization date cannot precede acquisition date.");

        if (DepreciationMethod == DepreciationMethod.UnitsOfProduction &&
            (!EstimatedTotalUnits.HasValue ||
             string.IsNullOrWhiteSpace(ProductionUnitOfMeasure)))
        {
            throw new InvalidOperationException(
                "Production capacity and unit of measure must be configured before capitalization.");
        }

        CapitalizationDate = capitalizationDate;
        Status = FixedAssetStatus.Active;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void AssociateAcquisitionJournal(Guid journalEntryId)
    {
        if (Status != FixedAssetStatus.Draft)
            throw new InvalidOperationException(
                "An acquisition journal can only be associated with a draft fixed asset.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Journal entry ID cannot be empty.",
                nameof(journalEntryId));

        if (AcquisitionJournalEntryId.HasValue)
            throw new InvalidOperationException(
                "An acquisition journal is already associated with this fixed asset.");

        AcquisitionJournalEntryId = journalEntryId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void TransferOwnership(
        Guid newCompanyId,
        Guid newAccountingBookId,
        Guid newCategoryId,
        DateOnly transferDate)
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
        {
            throw new InvalidOperationException(
                "Only active or fully depreciated assets can be transferred.");
        }

        if (newCompanyId == Guid.Empty ||
            newAccountingBookId == Guid.Empty ||
            newCategoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Destination company, accounting book, and category are required.");
        }

        if (newCompanyId == CompanyId &&
            newAccountingBookId == AccountingBookId)
        {
            throw new InvalidOperationException(
                "The destination must differ from the current company or accounting book.");
        }

        if (transferDate == default ||
            transferDate < AcquisitionDate ||
            (CapitalizationDate.HasValue &&
             transferDate < CapitalizationDate.Value))
        {
            throw new ArgumentException(
                "Transfer date cannot precede acquisition or capitalization date.");
        }

        CompanyId = newCompanyId;
        AccountingBookId = newAccountingBookId;
        CategoryId = newCategoryId;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ApplyRevaluation(decimal adjustment)
    {
        EnsureCapitalized();

        adjustment = decimal.Round(adjustment, 2);

        if (adjustment == 0)
            throw new ArgumentOutOfRangeException(nameof(adjustment));

        var newCarryingValue = NetBookValue + adjustment;

        if (newCarryingValue < 0)
            throw new InvalidOperationException(
                "Revaluation cannot reduce the carrying value below zero.");

        RevaluationAdjustment = decimal.Round(
            RevaluationAdjustment + adjustment, 2);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RecordImpairment(decimal amount)
    {
        EnsureCapitalized();

        amount = decimal.Round(amount, 2);

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (amount > NetBookValue)
            throw new InvalidOperationException(
                "Impairment cannot exceed the current carrying value.");

        AccumulatedImpairment = decimal.Round(
            AccumulatedImpairment + amount, 2);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReverseImpairment(
        decimal amount,
        decimal maximumPermittedReversal)
    {
        EnsureCapitalized();

        amount = decimal.Round(amount, 2);
        maximumPermittedReversal =
            decimal.Round(maximumPermittedReversal, 2);

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (maximumPermittedReversal < 0)
            throw new ArgumentOutOfRangeException(
                nameof(maximumPermittedReversal));

        if (amount > AccumulatedImpairment)
            throw new InvalidOperationException(
                "Impairment reversal cannot exceed accumulated impairment.");

        if (amount > maximumPermittedReversal)
            throw new InvalidOperationException(
                "Impairment reversal exceeds the permitted carrying-value limit.");

        AccumulatedImpairment = decimal.Round(
            AccumulatedImpairment - amount, 2);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateRevaluationSurplusBalance(decimal adjustment)
    {
        EnsureCapitalized();

        adjustment = decimal.Round(adjustment, 2);

        var newBalance = RevaluationSurplusBalance + adjustment;

        if (newBalance < 0)
            throw new InvalidOperationException(
                "Revaluation surplus balance cannot become negative.");

        RevaluationSurplusBalance = decimal.Round(newBalance, 2);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RecordDepreciation(decimal amount)
    {
        if (Status != FixedAssetStatus.Active)
            throw new InvalidOperationException(
                "Depreciation can only be recorded for active assets.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        amount = decimal.Round(amount, 2);

        var remainingDepreciableAmount =
            NetBookValue - ResidualValue;

        if (amount > remainingDepreciableAmount)
            throw new InvalidOperationException(
                "Depreciation cannot exceed the remaining depreciable amount.");

        AccumulatedDepreciation = decimal.Round(
            AccumulatedDepreciation + amount, 2);

        if (NetBookValue <= ResidualValue)
            Status = FixedAssetStatus.FullyDepreciated;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReverseDepreciation(decimal amount)
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
            throw new InvalidOperationException(
                "Depreciation can only be reversed for active or fully depreciated assets.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        amount = decimal.Round(amount, 2);

        if (amount > AccumulatedDepreciation)
            throw new InvalidOperationException(
                "Reversal cannot exceed accumulated depreciation.");

        AccumulatedDepreciation = decimal.Round(
            AccumulatedDepreciation - amount, 2);

        if (Status == FixedAssetStatus.FullyDepreciated &&
            NetBookValue > ResidualValue)
        {
            Status = FixedAssetStatus.Active;
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Dispose()
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
            throw new InvalidOperationException(
                "Only capitalized assets can be disposed.");

        Status = FixedAssetStatus.Disposed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RecordPartialDisposal(
        decimal acquisitionCostDisposed,
        decimal accumulatedDepreciationDisposed,
        decimal accumulatedImpairmentDisposed,
        decimal revaluationAdjustmentDisposed)
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
            throw new InvalidOperationException(
                "Only active or fully depreciated assets can have partial disposals.");

        if (acquisitionCostDisposed <= 0 ||
            acquisitionCostDisposed > AcquisitionCost)
            throw new ArgumentException(
                "Invalid acquisition cost disposal amount.");

        if (accumulatedDepreciationDisposed < 0 ||
            accumulatedDepreciationDisposed > AccumulatedDepreciation)
            throw new ArgumentException(
                "Invalid accumulated depreciation disposal amount.");

        if (accumulatedImpairmentDisposed < 0 ||
            accumulatedImpairmentDisposed > AccumulatedImpairment)
            throw new ArgumentException(
                "Invalid accumulated impairment disposal amount.");

        if (Math.Sign(revaluationAdjustmentDisposed) !=
                Math.Sign(RevaluationAdjustment) &&
            revaluationAdjustmentDisposed != 0)
            throw new ArgumentException(
                "Invalid revaluation adjustment disposal amount.");

        if (Math.Abs(revaluationAdjustmentDisposed) >
            Math.Abs(RevaluationAdjustment))
            throw new ArgumentException(
                "Revaluation adjustment disposal amount exceeds the asset balance.");

        AcquisitionCost = decimal.Round(AcquisitionCost - acquisitionCostDisposed, 2);
        AccumulatedDepreciation = decimal.Round(AccumulatedDepreciation - accumulatedDepreciationDisposed, 2);
        AccumulatedImpairment = decimal.Round(AccumulatedImpairment - accumulatedImpairmentDisposed, 2);
        RevaluationAdjustment = decimal.Round(RevaluationAdjustment - revaluationAdjustmentDisposed, 2);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void WriteOff()
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
            throw new InvalidOperationException(
                "Only capitalized assets can be written off.");

        Status = FixedAssetStatus.WrittenOff;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Retire()
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
        {
            throw new InvalidOperationException(
                "Only active or fully depreciated assets can be retired.");
        }

        Status = FixedAssetStatus.Retired;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void EnsureCapitalized()
    {
        if (Status != FixedAssetStatus.Active &&
            Status != FixedAssetStatus.FullyDepreciated)
        {
            throw new InvalidOperationException(
                "This operation requires a capitalized asset.");
        }
    }

    private static string NormalizeRequired(
        string value,
        int maxLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                $"{parameterName} is required.");

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
            throw new ArgumentException(
                $"{parameterName} cannot exceed {maxLength} characters.");

        return normalized;
    }

    private static string? NormalizeOptional(
        string? value,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.");

        return normalized;
    }

    private static string NormalizeCurrency(string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        var normalized = currencyCode.Trim().ToUpperInvariant();

        if (normalized.Length != 3)
            throw new ArgumentException(
                "Currency code must contain exactly three characters.");

        return normalized;
    }
}
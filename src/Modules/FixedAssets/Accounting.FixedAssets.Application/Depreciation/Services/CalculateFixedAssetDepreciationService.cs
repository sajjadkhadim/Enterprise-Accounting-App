
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class CalculateFixedAssetDepreciationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;

    public CalculateFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
    }

    public async Task<DepreciationCalculationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        CancellationToken cancellationToken = default,
        decimal? unitsProduced = null)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            assetId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        if (periodEndDate < periodStartDate)
        {
            throw new ArgumentException(
                "Period end date cannot be earlier than period start date.");
        }

        var asset = await _assetRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            cancellationToken);

        if (asset is null)
            throw new KeyNotFoundException("Fixed asset was not found.");

        if (asset.Status != FixedAssetStatus.Active)
        {
            throw new InvalidOperationException(
                "Depreciation can only be calculated for active assets.");
        }

        if (periodStartDate < asset.CapitalizationDate!.Value)
        {
            throw new InvalidOperationException(
                "Depreciation period cannot start before capitalization.");
        }

        if (asset.AccumulatedDepreciation >= asset.DepreciableAmount)
        {
            throw new InvalidOperationException(
                "The asset is already fully depreciated.");
        }

        var monthsInPeriod = GetMonthsInPeriod(
            asset.DepreciationFrequency,
            periodStartDate,
            periodEndDate);

        decimal depreciationAmount;

        switch (asset.DepreciationMethod)
        {
            case DepreciationMethod.StraightLine:
                if (unitsProduced.HasValue)
                {
                    throw new ArgumentException(
                        "Units produced can only be supplied for Units of Production depreciation.");
                }

                depreciationAmount = CalculateStraightLine(
                    asset.AcquisitionCost,
                    asset.ResidualValue,
                    asset.UsefulLifeMonths,
                    monthsInPeriod);
                break;

            case DepreciationMethod.DecliningBalance:
                if (unitsProduced.HasValue)
                {
                    throw new ArgumentException(
                        "Units produced can only be supplied for Units of Production depreciation.");
                }

                depreciationAmount = CalculateDecliningBalance(
                    asset.AcquisitionCost,
                    asset.ResidualValue,
                    asset.AccumulatedDepreciation,
                    asset.UsefulLifeMonths,
                    monthsInPeriod);
                break;

            case DepreciationMethod.UnitsOfProduction:
                if (!asset.EstimatedTotalUnits.HasValue ||
                    asset.EstimatedTotalUnits.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "The asset's estimated total production units are not configured.");
                }

                if (!unitsProduced.HasValue || unitsProduced.Value <= 0)
                {
                    throw new ArgumentException(
                        "Units produced must be greater than zero for Units of Production depreciation.");
                }

                if (unitsProduced.Value > asset.EstimatedTotalUnits.Value)
                {
                    throw new ArgumentException(
                        "Units produced cannot exceed the asset's estimated total production units.");
                }

                var previouslyRecordedUnits =
                    await _depreciationRepository.GetTotalUnitsProducedAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        assetId,
                        cancellationToken);

                if (previouslyRecordedUnits + unitsProduced.Value >
                    asset.EstimatedTotalUnits.Value)
                {
                    throw new InvalidOperationException(
                        "Cumulative production units would exceed the asset's estimated total production capacity.");
                }

                depreciationAmount = CalculateUnitsOfProduction(
                    asset.DepreciableAmount,
                    asset.EstimatedTotalUnits.Value,
                    unitsProduced.Value);
                break;

            default:
                throw new NotSupportedException(
                    $"Depreciation method '{asset.DepreciationMethod}' is not supported.");
        }

        var remainingDepreciableAmount =
            asset.DepreciableAmount - asset.AccumulatedDepreciation;

        depreciationAmount = decimal.Round(
            Math.Min(depreciationAmount, remainingDepreciableAmount),
            2,
            MidpointRounding.AwayFromZero);

        if (depreciationAmount <= 0)
        {
            throw new InvalidOperationException(
                "Calculated depreciation amount must be greater than zero.");
        }

        var accumulatedAfter = decimal.Round(
            asset.AccumulatedDepreciation + depreciationAmount, 2);

        var netBookValueAfter = decimal.Round(
            asset.AcquisitionCost - accumulatedAfter, 2);

        return new DepreciationCalculationResponse(
            asset.Id,
            asset.AssetCode,
            asset.Name,
            periodStartDate,
            periodEndDate,
            asset.AcquisitionCost,
            asset.ResidualValue,
            asset.DepreciableAmount,
            asset.AccumulatedDepreciation,
            depreciationAmount,
            accumulatedAfter,
            netBookValueAfter,
            asset.UsefulLifeMonths,
            asset.DepreciationMethod.ToString(),
            asset.DepreciationFrequency.ToString(),
            asset.CurrencyCode,
            asset.EstimatedTotalUnits,
            unitsProduced,
            asset.ProductionUnitOfMeasure);
    }

    private static decimal CalculateStraightLine(
        decimal acquisitionCost,
        decimal residualValue,
        int usefulLifeMonths,
        int monthsInPeriod)
    {
        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(usefulLifeMonths));

        var monthlyAmount =
            (acquisitionCost - residualValue) / usefulLifeMonths;

        return monthlyAmount * monthsInPeriod;
    }

    private static decimal CalculateDecliningBalance(
        decimal acquisitionCost,
        decimal residualValue,
        decimal accumulatedDepreciation,
        int usefulLifeMonths,
        int monthsInPeriod)
    {
        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(usefulLifeMonths));

        var openingNetBookValue =
            acquisitionCost - accumulatedDepreciation;

        var periodRate =
            (2m * monthsInPeriod) / usefulLifeMonths;

        var depreciationAmount =
            openingNetBookValue * periodRate;

        var remainingDepreciableAmount =
            openingNetBookValue - residualValue;

        return Math.Min(
            depreciationAmount,
            remainingDepreciableAmount);
    }

    private static decimal CalculateUnitsOfProduction(
        decimal depreciableAmount,
        decimal estimatedTotalUnits,
        decimal unitsProduced)
    {
        if (estimatedTotalUnits <= 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedTotalUnits));

        if (unitsProduced <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitsProduced));

        return (depreciableAmount / estimatedTotalUnits) * unitsProduced;
    }

    private static int GetMonthsInPeriod(
        DepreciationFrequency frequency,
        DateOnly startDate,
        DateOnly endDate)
    {
        if (startDate.Day != 1)
        {
            throw new ArgumentException(
                "Depreciation period must start on the first day of a month.");
        }

        var lastDay = DateTime.DaysInMonth(
            endDate.Year,
            endDate.Month);

        if (endDate.Day != lastDay)
        {
            throw new ArgumentException(
                "Depreciation period must end on the last day of a month.");
        }

        var months = (endDate.Year - startDate.Year) * 12
                     + endDate.Month - startDate.Month + 1;

        var isValid = frequency switch
        {
            DepreciationFrequency.Monthly => months == 1,
            DepreciationFrequency.Quarterly =>
                months == 3 && (startDate.Month - 1) % 3 == 0,
            DepreciationFrequency.SemiAnnually =>
                months == 6 && (startDate.Month == 1 || startDate.Month == 7),
            DepreciationFrequency.Annually =>
                months == 12 && startDate.Month == 1,
            _ => false
        };

        if (!isValid)
        {
            throw new ArgumentException(
                $"The requested dates do not represent a valid " +
                $"{frequency} depreciation period.");
        }

        return months;
    }
}

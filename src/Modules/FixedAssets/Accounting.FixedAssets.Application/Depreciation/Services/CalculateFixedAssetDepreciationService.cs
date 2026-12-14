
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
    private readonly IFixedAssetDepreciationAssumptionsRepository _assumptionsRepository;
    private readonly FixedAssetDepreciationCalculator _calculator;

    public CalculateFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IFixedAssetDepreciationAssumptionsRepository assumptionsRepository,
        FixedAssetDepreciationCalculator calculator)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _assumptionsRepository = assumptionsRepository;
        _calculator = calculator;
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

        if (!asset.CapitalizationDate.HasValue)
        {
            throw new InvalidOperationException(
                "The asset must be capitalized before depreciation.");
        }

        if (periodStartDate < asset.CapitalizationDate.Value)
        {
            throw new InvalidOperationException(
                "Depreciation period cannot start before capitalization.");
        }

        var firstDepreciationDate = new DateOnly(
            asset.CapitalizationDate!.Value.Year,
            asset.CapitalizationDate.Value.Month,
            1).AddMonths(1);

        if (periodStartDate < firstDepreciationDate)
        {
            throw new InvalidOperationException(
                "Depreciation cannot begin before the month following capitalization.");
        }

        var assumptions = await _assumptionsRepository.GetEffectiveAsync(
            tenantId,
            companyId,
            accountingBookId,
            assetId,
            periodStartDate,
            cancellationToken);

        // Legacy assets may not have an assumptions record because
        // the assumptions feature was introduced after their capitalization.
        if (assumptions is null &&
            (asset.AccumulatedImpairment > 0 ||
             asset.RevaluationAdjustment != 0))
        {
            throw new InvalidOperationException(
                "This asset has impairment or revaluation adjustments but no " +
                "historical depreciation assumptions. Historical assumptions " +
                "must be established before calculating further depreciation.");
        }

        var method = assumptions?.DepreciationMethod
                     ?? asset.DepreciationMethod;

        var frequency = assumptions?.DepreciationFrequency
                        ?? asset.DepreciationFrequency;

        var acquisitionCost = assumptions?.AcquisitionCost
                              ?? asset.AcquisitionCost;

        var residualValue = assumptions?.ResidualValue
                            ?? asset.ResidualValue;

        var usefulLifeMonths = assumptions?.UsefulLifeMonths
                               ?? asset.UsefulLifeMonths;

        var estimatedTotalUnits = assumptions?.EstimatedTotalUnits
                                  ?? asset.EstimatedTotalUnits;

        if (asset.NetBookValue <= residualValue)
        {
            throw new InvalidOperationException(
                "The asset has no remaining depreciable carrying amount.");
        }

        var monthsInPeriod = GetMonthsInPeriod(
            frequency,
            periodStartDate,
            periodEndDate);

        decimal? previouslyRecordedUnits = null;

        if (method == DepreciationMethod.UnitsOfProduction)
        {
            if (!estimatedTotalUnits.HasValue ||
                estimatedTotalUnits.Value <= 0)
            {
                throw new InvalidOperationException(
                    "The asset's estimated total production units are not configured.");
            }

            if (!unitsProduced.HasValue || unitsProduced.Value <= 0)
            {
                throw new ArgumentException(
                    "Units produced must be greater than zero for Units of Production depreciation.");
            }

            previouslyRecordedUnits =
                await _depreciationRepository.GetTotalUnitsProducedAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    assetId,
                    cancellationToken);

            if (previouslyRecordedUnits.Value + unitsProduced.Value >
                estimatedTotalUnits.Value)
            {
                throw new InvalidOperationException(
                    "Cumulative production units would exceed the asset's estimated total production capacity.");
            }
        }
        else if (unitsProduced.HasValue)
        {
            throw new ArgumentException(
                "Units produced can only be supplied for Units of Production depreciation.");
        }

        decimal depreciationAmount;

        if (assumptions is null)
        {
            // Preserve the original calculation for eligible legacy assets.
            depreciationAmount = _calculator.Calculate(
                method,
                acquisitionCost,
                residualValue,
                acquisitionCost - residualValue,
                asset.AccumulatedDepreciation,
                usefulLifeMonths,
                monthsInPeriod,
                estimatedTotalUnits,
                unitsProduced);
        }
        else
        {
            // Prospective calculation uses the current carrying amount,
            // remaining useful life and remaining production capacity.
            var elapsedMonths = GetElapsedMonths(
                assumptions.EffectiveFromDate,
                periodStartDate);

            var remainingUsefulLifeMonths = Math.Max(
                1,
                usefulLifeMonths - elapsedMonths);

            decimal? remainingEstimatedUnits = null;

            if (method == DepreciationMethod.UnitsOfProduction)
            {
                remainingEstimatedUnits =
                    estimatedTotalUnits!.Value -
                    previouslyRecordedUnits!.Value;

                if (remainingEstimatedUnits <= 0)
                {
                    throw new InvalidOperationException(
                        "No estimated production units remain for depreciation.");
                }
            }

            depreciationAmount = _calculator.CalculateProspective(
                method,
                asset.NetBookValue,
                residualValue,
                remainingUsefulLifeMonths,
                monthsInPeriod,
                estimatedTotalUnits,
                remainingEstimatedUnits,
                unitsProduced);
        }

        var depreciableCarryingAmount = asset.NetBookValue - residualValue;

        depreciationAmount = Math.Min(
            depreciationAmount,
            decimal.Round(
                depreciableCarryingAmount,
                2,
                MidpointRounding.AwayFromZero));

        var accumulatedAfter = decimal.Round(
            asset.AccumulatedDepreciation + depreciationAmount,
            2,
            MidpointRounding.AwayFromZero);

        var netBookValueAfter = decimal.Round(
            asset.NetBookValue - depreciationAmount,
            2,
            MidpointRounding.AwayFromZero);

        return new DepreciationCalculationResponse(
            asset.Id,
            asset.AssetCode,
            asset.Name,
            periodStartDate,
            periodEndDate,
            acquisitionCost,
            residualValue,
            asset.NetBookValue - residualValue,
            asset.AccumulatedDepreciation,
            depreciationAmount,
            accumulatedAfter,
            netBookValueAfter,
            usefulLifeMonths,
            method.ToString(),
            frequency.ToString(),
            asset.CurrencyCode,
            estimatedTotalUnits,
            unitsProduced,
            asset.ProductionUnitOfMeasure);
    }

    private static int GetElapsedMonths(
        DateOnly effectiveFromDate,
        DateOnly periodStartDate)
    {
        var months =
            (periodStartDate.Year - effectiveFromDate.Year) * 12 +
            periodStartDate.Month - effectiveFromDate.Month;

        if (periodStartDate.Day < effectiveFromDate.Day)
            months--;

        return Math.Max(0, months);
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
                months == 6 &&
                (startDate.Month == 1 || startDate.Month == 7),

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

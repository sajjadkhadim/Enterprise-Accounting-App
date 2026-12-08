
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class ForecastFixedAssetDepreciationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly FixedAssetDepreciationCalculator _calculator;

    public ForecastFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        FixedAssetDepreciationCalculator calculator)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _calculator = calculator;
    }

    public async Task<FixedAssetDepreciationForecastResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid assetId,
        FixedAssetDepreciationForecastRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            assetId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        if (request.NumberOfPeriods < 1 ||
            request.NumberOfPeriods > 120)
        {
            throw new ArgumentException(
                "Number of periods must be between 1 and 120.");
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
                "Depreciation can only be forecast for active assets.");
        }

        if (!asset.CapitalizationDate.HasValue)
        {
            throw new InvalidOperationException(
                "The asset must be capitalized before forecasting depreciation.");
        }

        if (request.ForecastStartDate < asset.CapitalizationDate.Value)
        {
            throw new ArgumentException(
                "Forecast cannot start before capitalization.");
        }

        if (request.ForecastStartDate.Day != 1)
        {
            throw new ArgumentException(
                "Forecast start date must be the first day of a month.");
        }

        var monthsPerPeriod = GetMonthsPerPeriod(
            asset.DepreciationFrequency);

        if ((request.ForecastStartDate.Month - 1) % monthsPerPeriod != 0)
        {
            throw new ArgumentException(
                "Forecast start date does not align with the asset's depreciation frequency.");
        }

        var plannedUnits = request.PlannedUnitsByPeriod
            ?? new Dictionary<DateOnly, decimal>();

        if (asset.DepreciationMethod ==
            DepreciationMethod.UnitsOfProduction)
        {
            if (!asset.EstimatedTotalUnits.HasValue ||
                asset.EstimatedTotalUnits.Value <= 0)
            {
                throw new InvalidOperationException(
                    "Estimated total production units are not configured.");
            }

            for (var i = 0; i < request.NumberOfPeriods; i++)
            {
                var periodStart = request.ForecastStartDate.AddMonths(
                    i * monthsPerPeriod);

                if (!plannedUnits.TryGetValue(
                        periodStart,
                        out var units) ||
                    units <= 0)
                {
                    throw new ArgumentException(
                        $"A positive planned production quantity is required for period starting {periodStart:yyyy-MM-dd}.");
                }
            }
        }
        else if (plannedUnits.Count > 0)
        {
            throw new ArgumentException(
                "Planned production units can only be supplied for Units of Production depreciation.");
        }

        var previouslyRecordedUnits = 0m;

        if (asset.DepreciationMethod ==
            DepreciationMethod.UnitsOfProduction)
        {
            previouslyRecordedUnits =
                await _depreciationRepository.GetTotalUnitsProducedAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    assetId,
                    cancellationToken);

            var forecastUnits = Enumerable.Range(
                    0,
                    request.NumberOfPeriods)
                .Sum(i => plannedUnits[
                    request.ForecastStartDate.AddMonths(
                        i * monthsPerPeriod)]);

            if (previouslyRecordedUnits + forecastUnits >
                asset.EstimatedTotalUnits!.Value)
            {
                throw new InvalidOperationException(
                    "Recorded and planned production units exceed the asset's estimated total production capacity.");
            }
        }

        var openingNetBookValue = asset.NetBookValue;
        var currentAccumulatedDepreciation =
            asset.AccumulatedDepreciation;

        var totalDepreciation = 0m;
        var periods =
            new List<FixedAssetDepreciationForecastPeriodResponse>();

        for (var i = 0; i < request.NumberOfPeriods; i++)
        {
            var periodStart = request.ForecastStartDate.AddMonths(
                i * monthsPerPeriod);

            var periodEnd = periodStart
                .AddMonths(monthsPerPeriod)
                .AddDays(-1);

            var remainingDepreciableAmount =
                asset.DepreciableAmount -
                currentAccumulatedDepreciation;

            if (remainingDepreciableAmount <= 0)
                break;

            decimal? unitsProduced = null;

            if (asset.DepreciationMethod ==
                DepreciationMethod.UnitsOfProduction)
            {
                unitsProduced = plannedUnits[periodStart];
            }

            var depreciationAmount = _calculator.Calculate(
                asset.DepreciationMethod,
                asset.AcquisitionCost,
                asset.ResidualValue,
                asset.DepreciableAmount,
                currentAccumulatedDepreciation,
                asset.UsefulLifeMonths,
                monthsPerPeriod,
                asset.EstimatedTotalUnits,
                unitsProduced);

            var depreciation = Math.Min(
                depreciationAmount,
                openingNetBookValue -
                totalDepreciation -
                asset.ResidualValue);

            depreciation = decimal.Round(
                depreciation,
                2,
                MidpointRounding.AwayFromZero);

            if (depreciation <= 0)
                break;

            currentAccumulatedDepreciation = decimal.Round(
                currentAccumulatedDepreciation + depreciation,
                2,
                MidpointRounding.AwayFromZero);

            totalDepreciation = decimal.Round(
                totalDepreciation + depreciation,
                2,
                MidpointRounding.AwayFromZero);

            var closingNetBookValue = decimal.Round(
                openingNetBookValue - totalDepreciation,
                2,
                MidpointRounding.AwayFromZero);

            periods.Add(
                new FixedAssetDepreciationForecastPeriodResponse(
                    periods.Count + 1,
                    periodStart,
                    periodEnd,
                    decimal.Round(
                        closingNetBookValue + depreciation,
                        2,
                        MidpointRounding.AwayFromZero),
                    unitsProduced ?? 0,
                    depreciation,
                    currentAccumulatedDepreciation,
                    closingNetBookValue));
        }

        var forecastEndDate = periods.Count == 0
            ? request.ForecastStartDate.AddDays(-1)
            : periods[^1].PeriodEndDate;

        return new FixedAssetDepreciationForecastResponse(
            asset.Id,
            asset.AssetCode,
            asset.Name,
            asset.CurrencyCode,
            asset.DepreciationMethod.ToString(),
            asset.DepreciationFrequency.ToString(),
            request.ForecastStartDate,
            forecastEndDate,
            openingNetBookValue,
            totalDepreciation,
            decimal.Round(
                openingNetBookValue - totalDepreciation,
                2,
                MidpointRounding.AwayFromZero),
            periods);
    }

    private static int GetMonthsPerPeriod(
        DepreciationFrequency frequency)
    {
        return frequency switch
        {
            DepreciationFrequency.Monthly => 1,
            DepreciationFrequency.Quarterly => 3,
            DepreciationFrequency.SemiAnnually => 6,
            DepreciationFrequency.Annually => 12,
            _ => throw new NotSupportedException(
                "Unsupported depreciation frequency.")
        };
    }
}

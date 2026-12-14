
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Application.Impairment.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class CalculateHypotheticalCarryingAmountService
    : IHypotheticalCarryingAmountService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IFixedAssetDepreciationAssumptionsRepository _assumptionsRepository;
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IFixedAssetCategoryMeasurementHistoryRepository _measurementHistoryRepository;

    public CalculateHypotheticalCarryingAmountService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IFixedAssetDepreciationAssumptionsRepository assumptionsRepository,
        IAssetRevaluationRepository revaluationRepository,
        IFixedAssetCategoryMeasurementHistoryRepository measurementHistoryRepository)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
        _assumptionsRepository = assumptionsRepository;
        _revaluationRepository = revaluationRepository;
        _measurementHistoryRepository = measurementHistoryRepository;
    }

    public async Task<HypotheticalCarryingAmountResult> CalculateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly assessmentDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
        {
            throw new ArgumentException("Valid tenant, company, accounting book and asset IDs are required.");
        }

        var asset = await _assetRepository.GetByIdAsync(
            tenantId, companyId, accountingBookId, fixedAssetId,
            cancellationToken);

        if (asset is null)
            throw new KeyNotFoundException("Fixed asset was not found.");

        if (!asset.CapitalizationDate.HasValue)
            throw new InvalidOperationException(
                "The asset must be capitalized before calculating its hypothetical carrying amount.");

        if (assessmentDate < asset.CapitalizationDate.Value)
            throw new ArgumentException(
                "Assessment date cannot be earlier than the asset capitalization date.");

        var firstDepreciationDate = new DateOnly(
            asset.CapitalizationDate.Value.Year,
            asset.CapitalizationDate.Value.Month,
            1).AddMonths(1);

        var measurementHistory =
            await _measurementHistoryRepository.GetEffectiveAsync(
                tenantId,
                companyId,
                accountingBookId,
                asset.CategoryId,
                assessmentDate,
                cancellationToken);

        if (measurementHistory is null)
            throw new InvalidOperationException(
                "The asset category has no measurement-model history for the assessment date.");

        if (measurementHistory.MeasurementModel != FixedAssetMeasurementModel.CostModel)
            throw new InvalidOperationException(
                "Hypothetical carrying amount reconstruction currently supports the cost model only. Revaluation-model reconstruction requires historical valuation evidence.");

        var assumptions = await _assumptionsRepository.GetHistoryThroughDateAsync(
            tenantId,
            companyId,
            accountingBookId,
            fixedAssetId,
            assessmentDate,
            cancellationToken);

        if (assumptions.Count == 0)
            throw new InvalidOperationException(
                "Depreciation assumptions history is missing. A reliable hypothetical carrying amount cannot be calculated.");

        if (assumptions.Any(x =>
                x.ChangeReason == DepreciationAssumptionChangeReason.Impairment))
        {
            throw new InvalidOperationException(
                "Depreciation assumptions were revised following an impairment. The pre-impairment depreciation assumptions must be reconstructed before calculating the hypothetical carrying amount.");
        }

        ValidateAssumptions(
            assumptions,
            asset.CapitalizationDate.Value,
            assessmentDate);

        var depreciationEntries =
            await _depreciationRepository.GetHistoricalMovementsThroughDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                fixedAssetId,
                assessmentDate,
                cancellationToken);

        var postedEntries = depreciationEntries
            .Where(x =>
                (x.Status == DepreciationEntryStatus.Posted ||
                 x.Status == DepreciationEntryStatus.NoDepreciation) &&
                x.PostedAtUtc.HasValue &&
                DateOnly.FromDateTime(x.PostedAtUtc.Value) <= assessmentDate &&
                (!x.ReversedAtUtc.HasValue ||
                 DateOnly.FromDateTime(x.ReversedAtUtc.Value) > assessmentDate))
            .OrderBy(x => x.PeriodStartDate)
            .ThenBy(x => x.PeriodEndDate)
            .ToList();

        if (postedEntries.Any(x => x.PeriodStartDate < firstDepreciationDate))
        {
            throw new InvalidOperationException(
                "Historical depreciation contains periods before the permitted first depreciation month.");
        }

        ValidateHistoricalPeriodContinuity(
            postedEntries,
            assumptions,
            firstDepreciationDate,
            assessmentDate);

        var revaluations =
            await _revaluationRepository.GetHistoricalMovementsThroughDateAsync(
                tenantId,
                companyId,
                accountingBookId,
                fixedAssetId,
                assessmentDate,
                cancellationToken);

        if (revaluations.Any(x =>
            x.RevaluationType ==
                AssetRevaluationType.UpwardRevaluation ||
            x.RevaluationType ==
                AssetRevaluationType.DownwardRevaluation))
        {
            throw new InvalidOperationException(
                "The hypothetical carrying amount cannot be reliably calculated because historical upward or downward revaluations exist. Revaluation-model reconstruction is required.");
        }

        if (revaluations.Any(x =>
                x.RevaluationType == AssetRevaluationType.Impairment ||
                x.RevaluationType == AssetRevaluationType.ImpairmentReversal))
        {
            throw new InvalidOperationException(
                "Historical impairment-related revaluation movements exist. The hypothetical carrying amount requires reconstruction of the pre-impairment depreciation assumptions before it can be calculated reliably.");
        }

        var effectiveRevaluations = revaluations
            .Where(x =>
                x.PostedAtUtc.HasValue &&
                DateOnly.FromDateTime(x.PostedAtUtc.Value) <= assessmentDate &&
                (!x.ReversedAtUtc.HasValue ||
                 DateOnly.FromDateTime(x.ReversedAtUtc.Value) > assessmentDate))
            .ToList();

        if (effectiveRevaluations.Any(x =>
                x.RevaluationType == AssetRevaluationType.UpwardRevaluation ||
                x.RevaluationType == AssetRevaluationType.DownwardRevaluation))
        {
            throw new InvalidOperationException(
                "Historical upward or downward revaluations exist. Cost-model reconstruction cannot safely ignore these movements.");
        }

        ValidateAssumptions(
            assumptions,
            asset.CapitalizationDate.Value,//.ToDateTime(TimeOnly.MinValue),
            assessmentDate);

        ValidateHistoricalPeriodContinuity(
            postedEntries,
            assumptions,
            firstDepreciationDate,
            assessmentDate);

        ValidateDepreciationPeriods(postedEntries);

        if (postedEntries.Count == 0 &&
            assessmentDate > asset.CapitalizationDate!.Value)
        {
            throw new InvalidOperationException(
                "No posted depreciation periods were found after capitalization. Historical completeness cannot be established.");
        }

        decimal hypotheticalCarryingAmount = asset.AcquisitionCost;
        decimal cumulativeUnitsProduced = 0m;

        foreach (var entry in postedEntries)
        {
            if (entry.PeriodEndDate > assessmentDate)
                continue;

            var periodAssumptions = assumptions
                .Where(x =>
                    x.EffectiveFromDate <= entry.PeriodStartDate &&
                    (!x.EffectiveToDate.HasValue ||
                     x.EffectiveToDate.Value >= entry.PeriodStartDate))
                .OrderByDescending(x => x.EffectiveFromDate)
                .FirstOrDefault();

            if (periodAssumptions is null)
            {
                throw new InvalidOperationException(
                    $"Depreciation assumptions are missing for period {entry.PeriodStartDate:yyyy-MM-dd}.");
            }

            var monthsInPeriod = GetMonthsInPeriod(
                entry.PeriodStartDate,
                entry.PeriodEndDate,
                periodAssumptions.DepreciationFrequency);

            var elapsedMonths = GetElapsedMonths(
                periodAssumptions.EffectiveFromDate,
                entry.PeriodStartDate);

            var remainingUsefulLifeMonths =
                periodAssumptions.UsefulLifeMonths - elapsedMonths;

            if (remainingUsefulLifeMonths <= 0)
            {
                throw new InvalidOperationException(
                    $"Remaining useful life is invalid for period {entry.PeriodStartDate:yyyy-MM-dd}.");
            }

            var unitsProduced = entry.UnitsProduced ?? 0m;

            if (periodAssumptions.DepreciationMethod ==
                DepreciationMethod.UnitsOfProduction)
            {
                if (!periodAssumptions.EstimatedTotalUnits.HasValue ||
                    periodAssumptions.EstimatedTotalUnits.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "Units of Production assumptions are incomplete.");
                }

                if (unitsProduced < 0)
                    throw new InvalidOperationException(
                        "Historical units produced cannot be negative.");

                var remainingUnits =
                    periodAssumptions.EstimatedTotalUnits.Value -
                    cumulativeUnitsProduced;

                if (remainingUnits <= 0 && unitsProduced > 0)
                {
                    throw new InvalidOperationException(
                        "Remaining estimated production units are zero or negative.");
                }

                hypotheticalCarryingAmount = CalculateUnitsOfProduction(
                    hypotheticalCarryingAmount,
                    periodAssumptions.ResidualValue,
                    remainingUnits,
                    unitsProduced);
            }
            else
            {
                hypotheticalCarryingAmount = CalculateTimeBasedDepreciation(
                    periodAssumptions.DepreciationMethod,
                    hypotheticalCarryingAmount,
                    periodAssumptions.ResidualValue,
                    remainingUsefulLifeMonths,
                    monthsInPeriod);
            }

            cumulativeUnitsProduced += unitsProduced;

            hypotheticalCarryingAmount = decimal.Round(
                hypotheticalCarryingAmount,
                2,
                MidpointRounding.AwayFromZero);
        }

        var hypotheticalAccumulatedDepreciation = decimal.Round(
            asset.AcquisitionCost - hypotheticalCarryingAmount,
            2,
            MidpointRounding.AwayFromZero);

        return new HypotheticalCarryingAmountResult(
            asset.Id,
            assessmentDate,
            hypotheticalCarryingAmount,
            hypotheticalAccumulatedDepreciation,
            0m,
            measurementHistory.MeasurementModel.ToString(),
            true);
    }

    private static void ValidateAssumptions(
    IReadOnlyList<Accounting.FixedAssets.Domain.Depreciation.Entities.FixedAssetDepreciationAssumptions> assumptions,
    DateOnly capitalizationDate,
    DateOnly assessmentDate)
    {
        if (assumptions.Count == 0)
            throw new InvalidOperationException(
                "Depreciation assumptions history is missing.");

        var ordered = assumptions
            .OrderBy(x => x.EffectiveFromDate)
            .ToList();

        // var capitalization = DateOnly.FromDateTime(capitalizationDate);

        if (ordered[0].EffectiveFromDate > capitalizationDate)
            throw new InvalidOperationException(
                "Initial depreciation assumptions do not cover the asset capitalization timeline.");

        for (var i = 0; i < ordered.Count; i++)
        {
            var current = ordered[i];

            if (current.EffectiveFromDate > assessmentDate)
                throw new InvalidOperationException(
                    "Depreciation assumptions contain a future effective date.");

            if (i == 0)
                continue;

            var previous = ordered[i - 1];

            if (!previous.EffectiveToDate.HasValue ||
                previous.EffectiveToDate.Value.AddDays(1) !=
                current.EffectiveFromDate)
            {
                throw new InvalidOperationException(
                    "Depreciation assumptions history contains a gap or overlapping effective periods.");
            }
        }

        var last = ordered[^1];

        if (last.EffectiveToDate.HasValue &&
            last.EffectiveToDate.Value < assessmentDate)
        {
            throw new InvalidOperationException(
                "Depreciation assumptions do not cover the assessment date.");
        }
    }

    private static void ValidateDepreciationPeriods(
    IReadOnlyList<Accounting.FixedAssets.Domain.Depreciation.Entities.FixedAssetDepreciation> entries)
    {
        for (var i = 0; i < entries.Count; i++)
        {
            var current = entries[i];

            if (current.PeriodEndDate < current.PeriodStartDate)
                throw new InvalidOperationException(
                    "A depreciation entry has an invalid period.");

            if (i == 0)
                continue;

            if (entries[i - 1].PeriodEndDate >= current.PeriodStartDate)
                throw new InvalidOperationException(
                    "Historical depreciation periods overlap.");
        }
    }

    private static decimal CalculateTimeBasedDepreciation(
        DepreciationMethod method,
        decimal openingCarryingAmount,
        decimal residualValue,
        int remainingUsefulLifeMonths,
        int monthsInPeriod)
    {
        var depreciableAmount = Math.Max(
            0m,
            openingCarryingAmount - residualValue);

        if (depreciableAmount == 0m)
            return openingCarryingAmount;

        decimal depreciation;

        switch (method)
        {
            case DepreciationMethod.StraightLine:
                depreciation =
                    depreciableAmount *
                    monthsInPeriod /
                    remainingUsefulLifeMonths;
                break;

            case DepreciationMethod.DecliningBalance:
                var rate = 2m * monthsInPeriod /
                           remainingUsefulLifeMonths;

                depreciation = openingCarryingAmount * rate;
                break;

            default:
                throw new InvalidOperationException(
                    "Unsupported depreciation method.");
        }

        depreciation = Math.Min(depreciation, depreciableAmount);

        return openingCarryingAmount - decimal.Round(
            depreciation,
            2,
            MidpointRounding.AwayFromZero);
    }

    private static decimal CalculateUnitsOfProduction(
        decimal openingCarryingAmount,
        decimal residualValue,
        decimal remainingEstimatedUnits,
        decimal unitsProduced)
    {
        if (unitsProduced == 0m)
            return openingCarryingAmount;

        if (remainingEstimatedUnits <= 0m)
            throw new InvalidOperationException(
                "Remaining estimated production units must be positive.");

        var depreciableAmount = Math.Max(
            0m,
            openingCarryingAmount - residualValue);

        var depreciation = depreciableAmount *
                          unitsProduced /
                          remainingEstimatedUnits;

        depreciation = Math.Min(depreciation, depreciableAmount);

        return openingCarryingAmount - decimal.Round(
            depreciation,
            2,
            MidpointRounding.AwayFromZero);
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
        DateOnly startDate,
        DateOnly endDate,
        DepreciationFrequency frequency)
    {
        var months =
            (endDate.Year - startDate.Year) * 12 +
            endDate.Month - startDate.Month + 1;

        var expectedMonths = frequency switch
        {
            DepreciationFrequency.Monthly => 1,
            DepreciationFrequency.Quarterly => 3,
            DepreciationFrequency.SemiAnnually => 6,
            DepreciationFrequency.Annually => 12,
            _ => throw new InvalidOperationException(
                "Unsupported depreciation frequency.")
        };

        if (months != expectedMonths ||
            startDate.Day != 1 ||
            endDate != new DateOnly(
                endDate.Year,
                endDate.Month,
                DateTime.DaysInMonth(endDate.Year, endDate.Month)))
        {
            throw new InvalidOperationException(
                "A historical depreciation period does not match its configured frequency.");
        }

        return months;
    }


    private static void ValidateHistoricalPeriodContinuity(
        IReadOnlyList<Accounting.FixedAssets.Domain.Depreciation.Entities.FixedAssetDepreciation> entries,
        IReadOnlyList<Accounting.FixedAssets.Domain.Depreciation.Entities.FixedAssetDepreciationAssumptions> assumptions,
        DateOnly firstDepreciationDate,
        DateOnly assessmentDate)
    {
        var orderedEntries = entries
            .Where(x => x.PeriodEndDate <= assessmentDate)
            .OrderBy(x => x.PeriodStartDate)
            .ToList();

        var expectedStart = firstDepreciationDate;
        var entryIndex = 0;

        while (true)
        {
            var effectiveAssumptions = assumptions
                .Where(x =>
                    x.EffectiveFromDate <= expectedStart &&
                    (!x.EffectiveToDate.HasValue ||
                     x.EffectiveToDate.Value >= expectedStart))
                .OrderByDescending(x => x.EffectiveFromDate)
                .FirstOrDefault();

            if (effectiveAssumptions is null)
                throw new InvalidOperationException(
                    $"Depreciation assumptions are missing for {expectedStart:yyyy-MM-dd}.");

            var months = effectiveAssumptions.DepreciationFrequency switch
            {
                DepreciationFrequency.Monthly => 1,
                DepreciationFrequency.Quarterly => 3,
                DepreciationFrequency.SemiAnnually => 6,
                DepreciationFrequency.Annually => 12,
                _ => throw new InvalidOperationException(
                    "Unsupported depreciation frequency.")
            };

            var expectedEnd = expectedStart
                .AddMonths(months)
                .AddDays(-1);

            if (effectiveAssumptions.EffectiveToDate.HasValue &&
                effectiveAssumptions.EffectiveToDate.Value < expectedEnd)
            {
                throw new InvalidOperationException(
                    $"Depreciation frequency or assumptions change inside the expected period beginning {expectedStart:yyyy-MM-dd}. Historical period boundaries require review.");
            }

            // An incomplete current period is not yet due for recording.
            if (expectedEnd > assessmentDate)
                break;

            if (entryIndex >= orderedEntries.Count)
                throw new InvalidOperationException(
                    $"Historical depreciation is incomplete. Missing period {expectedStart:yyyy-MM-dd} to {expectedEnd:yyyy-MM-dd}.");

            var actual = orderedEntries[entryIndex];

            if (actual.PeriodStartDate != expectedStart ||
                actual.PeriodEndDate != expectedEnd)
            {
                throw new InvalidOperationException(
                    $"Historical depreciation period mismatch. Expected {expectedStart:yyyy-MM-dd} to {expectedEnd:yyyy-MM-dd}.");
            }

            entryIndex++;
            expectedStart = expectedEnd.AddDays(1);
        }

        if (entryIndex != orderedEntries.Count)
            throw new InvalidOperationException(
                "Historical depreciation contains unexpected or overlapping periods.");
    }

}

using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetDepreciationForecastRepository
    : IFixedAssetDepreciationForecastRepository
{
    private readonly AppDbContext _context;
    private readonly FixedAssetDepreciationCalculator _calculator;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;

    public FixedAssetDepreciationForecastRepository(
        AppDbContext context,
        FixedAssetDepreciationCalculator calculator,
        IFixedAssetDepreciationRepository depreciationRepository)
    {
        _context = context;
        _calculator = calculator;
        _depreciationRepository = depreciationRepository;
    }

    public async Task<FixedAssetDepreciationForecastResponse> GetForecastAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationForecastQuery query,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company and accounting book are required.");
        }

        if (query.StartDate == default ||
            query.EndDate == default ||
            query.EndDate < query.StartDate)
        {
            throw new ArgumentException(
                "A valid forecast date range is required.");
        }

        var assetsQuery = _context.Set<FixedAsset>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == FixedAssetStatus.Active &&
                x.CapitalizationDate != null &&
                x.CapitalizationDate.Value <= query.StartDate);

        if (query.CategoryId.HasValue)
        {
            assetsQuery = assetsQuery.Where(
                x => x.CategoryId == query.CategoryId.Value);
        }

        if (query.FixedAssetId.HasValue)
        {
            assetsQuery = assetsQuery.Where(
                x => x.Id == query.FixedAssetId.Value);
        }

        var assets = await assetsQuery
            .OrderBy(x => x.AssetCode)
            .ToListAsync(cancellationToken);

        if (assets.Count == 0)
        {
            throw new KeyNotFoundException(
                "No eligible active fixed assets were found for the forecast criteria.");
        }

        // Revaluation and impairment are not yet supported by this forecast.
        if (assets.Any(x =>
            x.RevaluationAdjustment != 0 ||
            x.AccumulatedImpairment != 0 ||
            x.RevaluationSurplusBalance != 0))
        {
            throw new NotSupportedException(
                "The depreciation forecast cannot include assets with revaluation or impairment adjustments. " +
                "These assets require a forecast calculation that accounts for their valuation history.");
        }

        if (assets.Any(x =>
            x.DepreciationMethod == DepreciationMethod.UnitsOfProduction))
        {
            throw new NotSupportedException(
                "Forecasting Units of Production assets is not supported until planned production quantities are available.");
        }

        if (assets.Any(x =>
            x.DepreciationMethod != DepreciationMethod.StraightLine &&
            x.DepreciationMethod != DepreciationMethod.DecliningBalance))
        {
            throw new NotSupportedException(
                "One or more assets use an unsupported depreciation method.");
        }

        var currencies = assets
            .Select(x => x.CurrencyCode)
            .Distinct()
            .ToList();

        if (currencies.Count != 1)
        {
            throw new InvalidOperationException(
                "A depreciation forecast cannot combine assets with different currencies.");
        }

        var categoryIds = assets
            .Select(x => x.CategoryId)
            .Distinct()
            .ToList();

        var categories = await _context
            .Set<FixedAssetCategory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                categoryIds.Contains(x.Id))
            .ToDictionaryAsync(
                x => x.Id,
                x => x.Name,
                cancellationToken);

        var lines = new List<FixedAssetDepreciationForecastLineResponse>();

        foreach (var asset in assets)
        {
            if (!categories.TryGetValue(
                asset.CategoryId,
                out var categoryName))
            {
                throw new InvalidOperationException(
                    $"Category information is missing for asset '{asset.AssetCode}'.");
            }

            var depreciationPostedAfterStart =
                await _depreciationRepository
                    .GetPostedDepreciationTotalAfterDateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        asset.Id,
                        query.StartDate.AddDays(-1),
                        cancellationToken);

            var accumulatedDepreciation = decimal.Round(
                asset.AccumulatedDepreciation -
                depreciationPostedAfterStart,
                2,
                MidpointRounding.AwayFromZero);

            if (accumulatedDepreciation < 0)
            {
                throw new InvalidOperationException(
                    $"Unable to determine the opening accumulated depreciation for asset '{asset.AssetCode}'.");
            }

            if (accumulatedDepreciation >= asset.DepreciableAmount)
                continue;

            var postedDepreciationRecords = await _context
                .Set<FixedAssetDepreciation>()
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.CompanyId == companyId &&
                    x.AccountingBookId == accountingBookId &&
                    x.FixedAssetId == asset.Id &&
                    x.Status == DepreciationEntryStatus.Posted &&
                    x.PeriodEndDate >= query.StartDate &&
                    x.PeriodEndDate <= query.EndDate)
                .Select(x => new
                {
                    x.PeriodStartDate,
                    x.PeriodEndDate,
                    x.DepreciationAmount
                })
                .ToListAsync(cancellationToken);

            var postedPeriods = postedDepreciationRecords
                .GroupBy(x => (
                    x.PeriodStartDate,
                    x.PeriodEndDate))
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(x => x.DepreciationAmount));

            var firstPeriodStart = GetFirstPeriodStart(
                asset.DepreciationFrequency,
                query.StartDate);

            var periodStart = firstPeriodStart;

            while (true)
            {
                var periodEnd = GetPeriodEnd(
                    asset.DepreciationFrequency,
                    periodStart);

                if (periodEnd > query.EndDate)
                    break;

                var periodKey = (periodStart, periodEnd);

                if (periodStart < query.StartDate)
                {
                    if (postedPeriods.TryGetValue(
                        periodKey,
                        out var overlappingPostedAmount))
                    {
                        accumulatedDepreciation = decimal.Round(
                            accumulatedDepreciation + overlappingPostedAmount,
                            2,
                            MidpointRounding.AwayFromZero);
                    }

                    periodStart = periodEnd.AddDays(1);
                    continue;
                }

                if (postedPeriods.TryGetValue(
                    periodKey,
                    out var postedAmount))
                {
                    accumulatedDepreciation = decimal.Round(
                        accumulatedDepreciation + postedAmount,
                        2,
                        MidpointRounding.AwayFromZero);

                    periodStart = periodEnd.AddDays(1);
                    continue;
                }

                var remainingDepreciableAmount =
                    asset.DepreciableAmount - accumulatedDepreciation;

                if (remainingDepreciableAmount <= 0)
                    break;

                var monthsInPeriod = GetMonthsInPeriod(
                    asset.DepreciationFrequency);

                var depreciationAmount = _calculator.Calculate(
                    asset.DepreciationMethod,
                    asset.AcquisitionCost,
                    asset.ResidualValue,
                    asset.DepreciableAmount,
                    accumulatedDepreciation,
                    asset.UsefulLifeMonths,
                    monthsInPeriod);

                var openingNetBookValue = decimal.Round(
                    asset.AcquisitionCost - accumulatedDepreciation,
                    2,
                    MidpointRounding.AwayFromZero);

                accumulatedDepreciation = decimal.Round(
                    accumulatedDepreciation + depreciationAmount,
                    2,
                    MidpointRounding.AwayFromZero);

                var closingNetBookValue = decimal.Round(
                    asset.AcquisitionCost - accumulatedDepreciation,
                    2,
                    MidpointRounding.AwayFromZero);

                lines.Add(
                    new FixedAssetDepreciationForecastLineResponse(
                        asset.Id,
                        asset.AssetCode,
                        asset.Name,
                        asset.CategoryId,
                        categoryName,
                        asset.DepreciationMethod.ToString(),
                        periodStart,
                        periodEnd,
                        openingNetBookValue,
                        depreciationAmount,
                        closingNetBookValue,
                        asset.CurrencyCode));

                periodStart = periodEnd.AddDays(1);
            }
        }

        var periodSummaries = lines
            .GroupBy(x => new
            {
                x.PeriodStartDate,
                x.PeriodEndDate
            })
            .OrderBy(x => x.Key.PeriodStartDate)
            .Select(group =>
                new FixedAssetDepreciationForecastPeriodSummaryResponse(
                    group.Key.PeriodStartDate,
                    group.Key.PeriodEndDate,
                    group.Sum(x => x.ForecastDepreciation),
                    group.Select(x => x.FixedAssetId).Distinct().Count(),
                    currencies[0]))
            .ToList();

        return new FixedAssetDepreciationForecastResponse(
            query.StartDate,
            query.EndDate,
            currencies[0],
            lines.Sum(x => x.ForecastDepreciation),
            lines,
            periodSummaries);
    }

    private static DateOnly GetFirstPeriodStart(
        DepreciationFrequency frequency,
        DateOnly requestedStart)
    {
        return frequency switch
        {
            DepreciationFrequency.Monthly =>
                new DateOnly(
                    requestedStart.Year,
                    requestedStart.Month,
                    1),

            DepreciationFrequency.Quarterly =>
                new DateOnly(
                    requestedStart.Year,
                    ((requestedStart.Month - 1) / 3) * 3 + 1,
                    1),

            DepreciationFrequency.SemiAnnually =>
                new DateOnly(
                    requestedStart.Year,
                    requestedStart.Month <= 6 ? 1 : 7,
                    1),

            DepreciationFrequency.Annually =>
                new DateOnly(requestedStart.Year, 1, 1),

            _ => throw new NotSupportedException(
                $"Depreciation frequency '{frequency}' is not supported.")
        };
    }

    private static DateOnly GetPeriodEnd(
        DepreciationFrequency frequency,
        DateOnly periodStart)
    {
        var months = GetMonthsInPeriod(frequency);

        return periodStart.AddMonths(months).AddDays(-1);
    }

    private static int GetMonthsInPeriod(
        DepreciationFrequency frequency)
    {
        return frequency switch
        {
            DepreciationFrequency.Monthly => 1,
            DepreciationFrequency.Quarterly => 3,
            DepreciationFrequency.SemiAnnually => 6,
            DepreciationFrequency.Annually => 12,

            _ => throw new NotSupportedException(
                $"Depreciation frequency '{frequency}' is not supported.")
        };
    }
}

using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Depreciation.Repositories;

public sealed class FixedAssetDepreciationVarianceRepository
    : IFixedAssetDepreciationVarianceRepository
{
    private readonly AppDbContext _context;
    private readonly FixedAssetDepreciationCalculator _calculator;

    public FixedAssetDepreciationVarianceRepository(
        AppDbContext context,
        FixedAssetDepreciationCalculator calculator)
    {
        _context = context;
        _calculator = calculator;
    }

    public async Task<FixedAssetDepreciationVarianceReportResponse>
        GetVarianceReportAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            FixedAssetDepreciationVarianceQuery query,
            CancellationToken cancellationToken = default)
    {
        var assets = await _context.Set<FixedAsset>()
            .AsNoTracking()
            .Where(asset =>
                asset.TenantId == tenantId &&
                asset.CompanyId == companyId &&
                asset.AccountingBookId == accountingBookId &&
                asset.AcquisitionDate <= query.PeriodEndDate &&
                asset.Status != FixedAssetStatus.Draft &&
                asset.Status != FixedAssetStatus.Disposed &&
                asset.Status != FixedAssetStatus.WrittenOff &&
                (!query.CategoryId.HasValue ||
                asset.CategoryId == query.CategoryId.Value) &&
                (!query.FixedAssetId.HasValue ||
                asset.Id == query.FixedAssetId.Value))
            .Join(
                _context.Set<FixedAssetCategory>().AsNoTracking(),
                asset => new
                {
                    asset.TenantId,
                    asset.CompanyId,
                    asset.AccountingBookId,
                    CategoryId = asset.CategoryId
                },
                category => new
                {
                    category.TenantId,
                    category.CompanyId,
                    category.AccountingBookId,
                    CategoryId = category.Id
                },
                (asset, category) => new
                {
                    Asset = asset,
                    CategoryName = category.Name
                })
            .ToListAsync(cancellationToken);

        var assetIds = assets.Select(x => x.Asset.Id).ToArray();

        var depreciationRecords = await _context
            .Set<FixedAssetDepreciation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                assetIds.Contains(x.FixedAssetId) &&
                x.PeriodEndDate <= query.PeriodEndDate &&
                x.PeriodStartDate >= query.PeriodStartDate.AddYears(-100))
            .OrderBy(x => x.PeriodStartDate)
            .ThenBy(x => x.PeriodEndDate)
            .ToListAsync(cancellationToken);

        var items = new List<FixedAssetDepreciationVarianceResponse>();

        var totalForecast = 0m;
        var totalActual = 0m;
        var fullyPosted = 0;
        var partiallyPosted = 0;
        var notPosted = 0;

        foreach (var item in assets)
        {
            var asset = item.Asset;

            var records = depreciationRecords
                .Where(x => x.FixedAssetId == asset.Id)
                .ToList();

            var periodRecords = records
                .Where(x =>
                    x.PeriodStartDate >= query.PeriodStartDate &&
                    x.PeriodEndDate <= query.PeriodEndDate)
                .ToList();

            var postedRecords = periodRecords
                .Where(x => x.Status == DepreciationEntryStatus.Posted)
                .ToList();

            var actualDepreciation = postedRecords
                .Sum(x => x.DepreciationAmount);

            var actualUnits = periodRecords
                .Where(x =>
                    (x.Status == DepreciationEntryStatus.Posted ||
                     x.Status == DepreciationEntryStatus.Reversed) &&
                    x.UnitsProduced.HasValue)
                .Sum(x => x.UnitsProduced!.Value);

            var openingAccumulatedDepreciation =
                records
                    .Where(x =>
                        x.PeriodEndDate < query.PeriodStartDate &&
                        x.Status == DepreciationEntryStatus.Posted)
                    .OrderByDescending(x => x.PeriodEndDate)
                    .Select(x => (decimal?)x.AccumulatedDepreciationAfter)
                    .FirstOrDefault()
                ?? periodRecords
                    .OrderBy(x => x.PeriodStartDate)
                    .Select(x => (decimal?)x.AccumulatedDepreciationBefore)
                    .FirstOrDefault()
                ?? 0m;

            var monthsInPeriod = GetMonthsInPeriod(
                query.PeriodStartDate,
                query.PeriodEndDate,
                asset.DepreciationFrequency);

            var forecastDepreciation = 0m;

            if (asset.Status != FixedAssetStatus.FullyDepreciated &&
                asset.DepreciableAmount > openingAccumulatedDepreciation)
            {
                if (asset.DepreciationMethod ==
                    DepreciationMethod.UnitsOfProduction)
                {
                    if (actualUnits > 0)
                    {
                        forecastDepreciation = _calculator.Calculate(
                            asset.DepreciationMethod,
                            asset.AcquisitionCost,
                            asset.ResidualValue,
                            asset.DepreciableAmount,
                            openingAccumulatedDepreciation,
                            asset.UsefulLifeMonths,
                            monthsInPeriod,
                            asset.EstimatedTotalUnits,
                            actualUnits);
                    }
                }
                else
                {
                    forecastDepreciation = _calculator.Calculate(
                        asset.DepreciationMethod,
                        asset.AcquisitionCost,
                        asset.ResidualValue,
                        asset.DepreciableAmount,
                        openingAccumulatedDepreciation,
                        asset.UsefulLifeMonths,
                        monthsInPeriod,
                        asset.EstimatedTotalUnits);
                }
            }

            var expectedPeriods =
                monthsInPeriod / GetMonthsPerPeriod(asset.DepreciationFrequency);

            var postedPeriods = postedRecords
                .Select(x => new
                {
                    x.PeriodStartDate,
                    x.PeriodEndDate
                })
                .Distinct()
                .Count();

            var isFullyPosted = postedPeriods >= expectedPeriods;

            var variance = decimal.Round(
                actualDepreciation - forecastDepreciation,
                2);

            var variancePercentage = forecastDepreciation == 0
                ? 0m
                : decimal.Round(
                    variance / forecastDepreciation * 100m,
                    2);

            if (isFullyPosted)
                fullyPosted++;
            else if (postedPeriods > 0)
                partiallyPosted++;
            else
                notPosted++;

            totalForecast += forecastDepreciation;
            totalActual += actualDepreciation;

            items.Add(new FixedAssetDepreciationVarianceResponse(
                asset.Id,
                asset.AssetCode,
                asset.Name,
                asset.CurrencyCode,
                query.PeriodStartDate,
                query.PeriodEndDate,
                decimal.Round(forecastDepreciation, 2),
                decimal.Round(actualDepreciation, 2),
                variance,
                variancePercentage,
                isFullyPosted));
        }

        totalForecast = decimal.Round(totalForecast, 2);
        totalActual = decimal.Round(totalActual, 2);

        return new FixedAssetDepreciationVarianceReportResponse(
            query.PeriodStartDate,
            query.PeriodEndDate,
            items.Count,
            totalForecast,
            totalActual,
            decimal.Round(totalActual - totalForecast, 2),
            fullyPosted,
            partiallyPosted,
            notPosted,
            items);
    }

    private static int GetMonthsInPeriod(
        DateOnly startDate,
        DateOnly endDate,
        DepreciationFrequency frequency)
    {
        if (startDate.Day != 1 ||
            endDate.Day != DateTime.DaysInMonth(
                endDate.Year,
                endDate.Month))
        {
            throw new ArgumentException(
                "The reporting period must start on the first day and end on the last day of a month.");
        }

        var months =
            (endDate.Year - startDate.Year) * 12 +
            endDate.Month - startDate.Month + 1;

        var frequencyMonths = GetMonthsPerPeriod(frequency);

        if (months <= 0 || months % frequencyMonths != 0)
        {
            throw new ArgumentException(
                "The reporting period must align with the asset depreciation frequency.");
        }

        return months;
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


using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class GetFixedAssetDisposalReportService
{
    private readonly IFixedAssetDisposalRepository _repository;

    public GetFixedAssetDisposalReportService(
        IFixedAssetDisposalRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDisposalReportResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string currencyCode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A valid three-character currency code is required.");
        }

        if (fromDate.HasValue &&
            toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new ArgumentException(
                "The start date cannot be later than the end date.");
        }

        var disposals = await _repository.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

        var filtered = disposals
            .Where(x =>
                string.Equals(
                    x.CurrencyCode,
                    normalizedCurrency,
                    StringComparison.OrdinalIgnoreCase) &&
                (!fromDate.HasValue || x.DisposalDate >= fromDate.Value) &&
                (!toDate.HasValue || x.DisposalDate <= toDate.Value))
            .ToList();

        var byMethod = filtered
            .GroupBy(x => x.DisposalMethod)
            .Select(group => new FixedAssetDisposalMethodSummary(
                group.Key,
                group.Count(),
                group.Sum(x => x.NetBookValue),
                group.Sum(x => x.GainOrLoss)))
            .OrderBy(x => x.DisposalMethod)
            .ToList();

        var byStatus = filtered
            .GroupBy(x => x.Status)
            .Select(group => new FixedAssetDisposalStatusSummary(
                group.Key,
                group.Count(),
                group.Sum(x => x.NetBookValue),
                group.Sum(x => x.GainOrLoss)))
            .OrderBy(x => x.Status)
            .ToList();

        return new FixedAssetDisposalReportResponse(
            filtered.Count,
            filtered.Sum(x => x.OriginalCost),
            filtered.Sum(x => x.AccumulatedDepreciation),
            filtered.Sum(x => x.AccumulatedImpairment),
            filtered.Sum(x => x.NetBookValue),
            filtered.Sum(x => x.DisposalProceeds),
            filtered.Sum(x => x.DisposalCosts),
            filtered.Sum(x => x.GainOrLoss),
            normalizedCurrency,
            byMethod,
            byStatus);
    }
}

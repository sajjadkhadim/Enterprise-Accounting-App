
using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class GetFixedAssetRetirementReportService
{
    private readonly IFixedAssetRetirementRepository _repository;

    public GetFixedAssetRetirementReportService(
        IFixedAssetRetirementRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetRetirementReportResponse> ExecuteAsync(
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
            throw new ArgumentException("Tenant, company, and accounting book are required.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            throw new ArgumentException("The start date cannot be after the end date.");

        var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

        var retirements = (await _repository.GetAllAsync(
                tenantId, companyId, accountingBookId, cancellationToken))
            .Where(x => x.CurrencyCode == normalizedCurrency)
            .Where(x => !fromDate.HasValue || x.RetirementDate >= fromDate.Value)
            .Where(x => !toDate.HasValue || x.RetirementDate <= toDate.Value)
            .ToList();

        var byReason = retirements
            .GroupBy(x => x.Reason)
            .Select(group => new FixedAssetRetirementReasonSummary(
                group.Key,
                group.Count(),
                decimal.Round(group.Sum(x => x.DecommissioningCost), 2)))
            .OrderBy(x => x.Reason)
            .ToList();

        var byStatus = retirements
            .GroupBy(x => x.Status)
            .Select(group => new FixedAssetRetirementStatusSummary(
                group.Key,
                group.Count(),
                decimal.Round(group.Sum(x => x.DecommissioningCost), 2)))
            .OrderBy(x => x.Status)
            .ToList();

        return new FixedAssetRetirementReportResponse(
            retirements.Count,
            decimal.Round(retirements.Sum(x => x.DecommissioningCost), 2),
            normalizedCurrency,
            byReason,
            byStatus);
    }
}

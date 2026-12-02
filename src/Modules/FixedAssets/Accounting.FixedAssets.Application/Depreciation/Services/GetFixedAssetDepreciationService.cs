
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class GetFixedAssetDepreciationService
{
    private readonly IFixedAssetDepreciationRepository _repository;

    public GetFixedAssetDepreciationService(
        IFixedAssetDepreciationRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDepreciationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid depreciationId,
        CancellationToken cancellationToken = default)
    {
        var depreciation = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            depreciationId,
            cancellationToken);

        if (depreciation is null)
            throw new InvalidOperationException(
                "Fixed asset depreciation record was not found.");

        return new FixedAssetDepreciationResponse(
            depreciation.Id,
            depreciation.FixedAssetId,
            depreciation.PeriodStartDate,
            depreciation.PeriodEndDate,
            depreciation.DepreciationAmount,
            depreciation.AccumulatedDepreciationBefore,
            depreciation.AccumulatedDepreciationAfter,
            depreciation.UnitsProduced,
            depreciation.JournalEntryId,
            depreciation.Status,
            depreciation.CreatedAtUtc,
            depreciation.PostedAtUtc,
            depreciation.ReversedAtUtc);
    }
}

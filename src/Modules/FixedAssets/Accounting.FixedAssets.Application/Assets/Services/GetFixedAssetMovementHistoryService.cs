
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class GetFixedAssetMovementHistoryService
{
    private readonly IFixedAssetBalanceHistoryRepository _repository;

    public GetFixedAssetMovementHistoryService(
        IFixedAssetBalanceHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<FixedAssetMovementResponse>>
        ExecuteAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid fixedAssetId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        var history = await _repository.GetByAssetAsync(
            tenantId,
            companyId,
            accountingBookId,
            fixedAssetId,
            cancellationToken);

        var result = new List<FixedAssetMovementResponse>(history.Count);

        for (var i = 0; i < history.Count; i++)
        {
            var current = history[i];
            var previous = i > 0 ? history[i - 1] : null;

            result.Add(new FixedAssetMovementResponse(
                current.Id,
                current.EffectiveDate,
                current.RecordedAtUtc,
                current.MovementType,
                current.CategoryId,
                current.AssetAccountId,
                current.AccumulatedDepreciationAccountId,
                current.JournalEntryId,
                current.CurrencyCode,
                previous?.AcquisitionCost ?? 0,
                current.AcquisitionCost,
                previous?.AccumulatedDepreciation ?? 0,
                current.AccumulatedDepreciation,
                previous?.AccumulatedImpairment ?? 0,
                current.AccumulatedImpairment,
                previous?.RevaluationAdjustment ?? 0,
                current.RevaluationAdjustment,
                previous?.NetBookValue ?? 0,
                current.NetBookValue));
        }

        return result;
    }
}

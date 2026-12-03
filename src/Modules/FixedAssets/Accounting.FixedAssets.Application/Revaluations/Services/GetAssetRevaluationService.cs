
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class GetAssetRevaluationService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;

    public GetAssetRevaluationService(
        IAssetRevaluationRepository revaluationRepository)
    {
        _revaluationRepository = revaluationRepository;
    }

    public async Task<AssetRevaluationResponse?> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        var revaluation = await _revaluationRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            cancellationToken);

        if (revaluation is null)
            return null;

        return new AssetRevaluationResponse(
            revaluation.Id,
            revaluation.CompanyId,
            revaluation.AccountingBookId,
            revaluation.FixedAssetId,
            revaluation.ReferenceNumber,
            revaluation.Reason,
            revaluation.RevaluationType,
            revaluation.Status,
            revaluation.RevaluationDate,
            revaluation.PreviousCarryingValue,
            revaluation.NewCarryingValue,
            revaluation.AdjustmentAmount,
            revaluation.CurrencyCode,
            revaluation.ValuationMethod,
            revaluation.ValuationReference,
            revaluation.JournalEntryId,
            revaluation.ReversalJournalEntryId,
            revaluation.CreatedByUserId,
            revaluation.CreatedAtUtc,
            revaluation.ApprovedByUserId,
            revaluation.ApprovedAtUtc,
            revaluation.PostedAtUtc,
            revaluation.ReversedAtUtc,
            revaluation.CancelledAtUtc);
    }
}

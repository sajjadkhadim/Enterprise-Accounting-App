using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class GetFixedAssetDisposalService
{
    private readonly IFixedAssetDisposalRepository _repository;

    public GetFixedAssetDisposalService(
        IFixedAssetDisposalRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDisposalResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken = default)
    {
        var disposal = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            disposalId,
            cancellationToken);

        if (disposal is null)
            throw new InvalidOperationException(
                "Fixed asset disposal record was not found.");

        
            return new FixedAssetDisposalResponse(
                disposal.Id,
                disposal.FixedAssetId,
                disposal.DisposalMethod,
                disposal.DisposalScope,
                disposal.DisposalPercentage,
                disposal.DisposalDate,
                disposal.OriginalCost,
                disposal.AccumulatedDepreciation,
                disposal.AccumulatedImpairment,
                disposal.RevaluationAdjustment,
                disposal.NetBookValue,
                disposal.DisposalProceeds,
                disposal.DisposalCosts,
                disposal.GainOrLoss,
                disposal.CurrencyCode,
                disposal.Description,
                disposal.JournalEntryId,
                disposal.Status,
                disposal.RejectionReason,
                disposal.CreatedAtUtc,
                disposal.SubmittedAtUtc,
                disposal.ApprovedAtUtc,
                disposal.RejectedAtUtc,
                disposal.PostedAtUtc);
    }
}
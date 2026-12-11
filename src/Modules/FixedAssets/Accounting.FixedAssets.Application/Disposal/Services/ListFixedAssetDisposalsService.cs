
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class ListFixedAssetDisposalsService
{
    private readonly IFixedAssetDisposalRepository _repository;

    public ListFixedAssetDisposalsService(
        IFixedAssetDisposalRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<FixedAssetDisposalResponse>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        var disposals = await _repository.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return disposals.Select(disposal =>
            new FixedAssetDisposalResponse(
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
                disposal.PostedAtUtc))
            .ToList();
    }
}

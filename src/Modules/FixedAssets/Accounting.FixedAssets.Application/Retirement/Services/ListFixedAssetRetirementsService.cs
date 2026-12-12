using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class ListFixedAssetRetirementsService
{
    private readonly IFixedAssetRetirementRepository _repository;

    public ListFixedAssetRetirementsService(
        IFixedAssetRetirementRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<FixedAssetRetirementResponse>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and accounting book are required.");

        var retirements = await _repository.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return retirements.Select(x => new FixedAssetRetirementResponse(
            x.Id,
            x.FixedAssetId,
            x.Reason,
            x.RetirementDate,
            x.Description,
            x.DecommissioningCost,
            x.CurrencyCode,
            x.EvidenceReference,
            x.EvidenceFileName,
            x.Status,
            x.RejectionReason,
            x.CreatedAtUtc,
            x.SubmittedAtUtc,
            x.ApprovedAtUtc,
            x.RejectedAtUtc,
            x.CompletedAtUtc,
            x.CompletedByUserId)).ToList();
    }
}
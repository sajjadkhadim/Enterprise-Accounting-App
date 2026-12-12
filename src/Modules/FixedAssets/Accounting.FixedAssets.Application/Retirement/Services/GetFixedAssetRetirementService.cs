
using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class GetFixedAssetRetirementService
{
    private readonly IFixedAssetRetirementRepository _repository;

    public GetFixedAssetRetirementService(
        IFixedAssetRetirementRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetRetirementResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            retirementId == Guid.Empty)
            throw new ArgumentException("Tenant, company, accounting book, and retirement IDs are required.");

        var retirement = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            retirementId,
            cancellationToken);

        if (retirement is null)
            throw new InvalidOperationException("Asset retirement record was not found.");

        return new FixedAssetRetirementResponse(
            retirement.Id,
            retirement.FixedAssetId,
            retirement.Reason,
            retirement.RetirementDate,
            retirement.Description,
            retirement.DecommissioningCost,
            retirement.CurrencyCode,
            retirement.EvidenceReference,
            retirement.EvidenceFileName,
            retirement.Status,
            retirement.RejectionReason,
            retirement.CreatedAtUtc,
            retirement.SubmittedAtUtc,
            retirement.ApprovedAtUtc,
            retirement.RejectedAtUtc,
            retirement.CompletedAtUtc,
            retirement.CompletedByUserId);
    }
}

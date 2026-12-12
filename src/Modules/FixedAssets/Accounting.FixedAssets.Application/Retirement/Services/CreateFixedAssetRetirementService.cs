
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Retirement.Entities;
using Accounting.FixedAssets.Domain.Retirement.Enums;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class CreateFixedAssetRetirementService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetRetirementRepository _retirementRepository;
    private readonly RecordFixedAssetRetirementHistoryService _historyService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetRetirementService(
        IFixedAssetRepository assetRepository,
        IFixedAssetRetirementRepository retirementRepository,
        RecordFixedAssetRetirementHistoryService historyService,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _retirementRepository = retirementRepository;
        _historyService = historyService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetRetirementResponse> ExecuteAsync(
        Guid accountingBookId,
        CreateFixedAssetRetirementRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (accountingBookId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book and user IDs are required.");

        ArgumentNullException.ThrowIfNull(request);

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var asset = await _assetRepository.GetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                request.FixedAssetId,
                ct);

            if (asset is null)
                throw new InvalidOperationException("The fixed asset was not found.");

            if (asset.Status != FixedAssetStatus.Active &&
                asset.Status != FixedAssetStatus.FullyDepreciated)
            {
                throw new InvalidOperationException(
                    "Only active or fully depreciated assets can be retired.");
            }

            var hasActiveRetirement =
                await _retirementRepository.HasActiveRetirementAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    request.FixedAssetId,
                    ct);

            if (hasActiveRetirement)
                throw new InvalidOperationException(
                    "An active retirement request already exists for this asset.");

            var retirement = new FixedAssetRetirement(
                tenantId,
                companyId,
                accountingBookId,
                request.FixedAssetId,
                request.Reason,
                request.RetirementDate,
                request.Description,
                request.DecommissioningCost,
                request.CurrencyCode,
                request.EvidenceReference,
                request.EvidenceFileName);

            await _retirementRepository.AddAsync(retirement, ct);

            await _historyService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                retirement.Id,
                AssetRetirementStatus.Draft,
                "Created",
                userId,
                "Fixed asset retirement request created.",
                ct);

            await _retirementRepository.SaveChangesAsync(ct);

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
        }, cancellationToken);
    }
}


using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Enums;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class CreateFixedAssetImpairmentService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetImpairmentRepository _impairmentRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RecordFixedAssetImpairmentHistoryService _historyService;

    public CreateFixedAssetImpairmentService(
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetImpairmentRepository impairmentRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork,
        RecordFixedAssetImpairmentHistoryService historyService)
    {
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _impairmentRepository = impairmentRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
        _historyService = historyService;
    }

    public async Task<FixedAssetImpairmentResponse> ExecuteAsync(
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetImpairmentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book is required.",
                nameof(accountingBookId));

        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID is required.",
                nameof(userId));

        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.IsDefined(request.ImpairmentType))
            throw new ArgumentException(
                "Invalid impairment type.",
                nameof(request));

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var asset = await _assetRepository.GetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                request.FixedAssetId,
                ct);

            if (asset is null)
                throw new InvalidOperationException(
                    "Fixed asset was not found.");

            var category = await _categoryRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                asset.CategoryId,
                ct);

            if (category is null)
                throw new InvalidOperationException(
                    "Fixed asset category was not found.");

            if (asset.Status is not (
                FixedAssetStatus.Active or
                FixedAssetStatus.FullyDepreciated))
            {
                throw new InvalidOperationException(
                    "Only active or fully depreciated assets can be impaired.");
            }

            if (!string.Equals(
                asset.CurrencyCode,
                request.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Impairment currency must match the asset currency.");
            }

            if (await _impairmentRepository.HasActiveImpairmentAsync(
                tenantId,
                companyId,
                accountingBookId,
                asset.Id,
                ct))
            {
                throw new InvalidOperationException(
                    "An active impairment assessment already exists for this asset.");
            }

            if (request.CarryingAmountBefore != asset.NetBookValue)
                throw new InvalidOperationException(
                    "Carrying amount must match the asset's current net book value.");

            var postedAssessments =
                await _impairmentRepository.GetPostedByAssetAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    ct);

            if (request.AssessmentDate < asset.CapitalizationDate)
                throw new InvalidOperationException(
                    "Impairment assessment date cannot precede asset capitalization date.");

            if (request.AssessmentDate >
                DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new InvalidOperationException(
                    "Impairment assessment date cannot be in the future.");
            }

            if (request.ImpairmentType == AssetImpairmentType.Initial)
            {
                if (request.RecoverableAmount >= request.CarryingAmountBefore)
                    throw new InvalidOperationException(
                        "Recoverable amount must be less than carrying amount for an initial impairment.");
            }
            else
            {
                var outstandingImpairment = postedAssessments.Sum(x =>
                    x.ImpairmentType == AssetImpairmentType.Initial
                        ? x.ImpairmentAmount
                        : -x.ImpairmentAmount);

                if (outstandingImpairment <= 0)
                    throw new InvalidOperationException(
                        "There is no outstanding impairment to reverse.");

                if (request.RecoverableAmount <= request.CarryingAmountBefore)
                    throw new InvalidOperationException(
                        "Recoverable amount must exceed carrying amount for an impairment reversal.");

                var reversalAmount =
                    request.RecoverableAmount - request.CarryingAmountBefore;

                if (reversalAmount > outstandingImpairment)
                    throw new InvalidOperationException(
                        "The reversal cannot exceed the outstanding impairment amount.");

                // The IAS 36 reversal ceiling will be enforced here
                // after the hypothetical carrying amount reconstruction
                // is implemented for the applicable measurement model.
            }

            var impairment = new FixedAssetImpairment(
                tenantId,
                companyId,
                accountingBookId,
                asset.Id,
                request.ImpairmentType,
                request.AssessmentDate,
                request.CarryingAmountBefore,
                request.RecoverableAmount,
                request.CurrencyCode,
                request.Description);

            await _impairmentRepository.AddAsync(impairment, ct);
            await _impairmentRepository.SaveChangesAsync(ct);

            await _historyService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                impairment.Id,
                impairment.Status,
                "Created",
                userId,
                "Impairment assessment created.",
                ct);

            return new FixedAssetImpairmentResponse(
                impairment.Id,
                impairment.FixedAssetId,
                impairment.ImpairmentType,
                impairment.AssessmentDate,
                impairment.CarryingAmountBefore,
                impairment.RecoverableAmount,
                impairment.ImpairmentAmount,
                impairment.CurrencyCode,
                impairment.Description,
                impairment.Status,
                impairment.JournalEntryId,
                impairment.RejectionReason,
                impairment.CreatedAtUtc,
                impairment.SubmittedAtUtc,
                impairment.ApprovedAtUtc,
                impairment.RejectedAtUtc,
                impairment.PostedAtUtc);
        }, cancellationToken);
    }
}

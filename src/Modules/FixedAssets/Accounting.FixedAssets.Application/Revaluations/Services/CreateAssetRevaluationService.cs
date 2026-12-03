using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class CreateAssetRevaluationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAssetRevaluationService(
        IFixedAssetRepository assetRepository,
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _revaluationRepository = revaluationRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateAssetRevaluationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and user IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync<Guid>(
            async ct =>
            {
                var asset = await _assetRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    request.FixedAssetId,
                    ct);

                if (asset is null)
                    throw new InvalidOperationException(
                        "Fixed asset was not found.");

                if (asset.Status != FixedAssetStatus.Active &&
                    asset.Status != FixedAssetStatus.FullyDepreciated)
                {
                    throw new InvalidOperationException(
                        "Only active or fully depreciated assets can be revalued.");
                }

                if (request.RevaluationDate < asset.AcquisitionDate)
                    throw new InvalidOperationException(
                        "Revaluation date cannot be earlier than the acquisition date.");

                var duplicateReference =
                    await _revaluationRepository.ExistsByReferenceNumberAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        request.ReferenceNumber,
                        ct);

                if (duplicateReference)
                    throw new InvalidOperationException(
                        "A revaluation with this reference number already exists.");

                var revaluation = new AssetRevaluation(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    request.ReferenceNumber,
                    request.Reason,
                    request.RevaluationType,
                    request.RevaluationDate,
                    asset.NetBookValue,
                    request.NewCarryingValue,
                    asset.CurrencyCode,
                    userId,
                    request.ValuationMethod,
                    request.ValuationReference);

                await _revaluationRepository.AddAsync(revaluation, ct);

                var auditLog = new AssetRevaluationAuditLog(
                    tenantId,
                    revaluation.Id,
                    AssetRevaluationAuditAction.Created,
                    userId,
                    revaluation.Reason,
                    revaluation.PreviousCarryingValue,
                    revaluation.NewCarryingValue);

                await _auditLogRepository.AddAsync(auditLog, ct);

                await _revaluationRepository.SaveChangesAsync(ct);

                return revaluation.Id;
            },
            cancellationToken);
    }
}
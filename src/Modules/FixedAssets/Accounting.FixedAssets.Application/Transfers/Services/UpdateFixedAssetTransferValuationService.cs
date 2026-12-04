using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class UpdateFixedAssetTransferValuationService
{
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFixedAssetTransferValuationService(
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        Guid userId,
        UpdateFixedAssetTransferValuationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (!Enum.IsDefined(request.ValuationMethod))
            throw new ArgumentException("Invalid valuation method.");

        return await _unitOfWork.ExecuteInTransactionAsync<bool>(
            async ct =>
            {
                var transfer = await _transferRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    transferId,
                    ct);

                if (transfer is null)
                    throw new InvalidOperationException(
                        "Fixed asset transfer was not found.");

                var previousValuationMethod = transfer.ValuationMethod;
                var previousTransferValue = transfer.TransferValue;

                transfer.UpdateValuation(
                    request.ValuationMethod,
                    request.TransferValue);

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.ValuationUpdated,
                    performedByUserId: userId,
                    reason: transfer.Reason,
                    previousValuationMethod: previousValuationMethod,
                    newValuationMethod: transfer.ValuationMethod,
                    previousTransferValue: previousTransferValue,
                    newTransferValue: transfer.TransferValue);

                await _auditLogRepository.AddAsync(auditLog, ct);
                await _transferRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}
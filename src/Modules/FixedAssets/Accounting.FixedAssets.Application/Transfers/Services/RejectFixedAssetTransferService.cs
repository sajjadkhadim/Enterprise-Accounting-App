
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class RejectFixedAssetTransferService
{
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectFixedAssetTransferService(
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        Guid userId,
        string rejectionReason,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (string.IsNullOrWhiteSpace(rejectionReason))
            throw new ArgumentException(
                "Rejection reason is required.");

        rejectionReason = rejectionReason.Trim();

        if (rejectionReason.Length > 1000)
            throw new ArgumentException(
                "Rejection reason cannot exceed 1000 characters.");

        return _unitOfWork.ExecuteInTransactionAsync<bool>(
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

                var (submissionLogs, _) =
                    await _auditLogRepository.GetByTransferIdAsync(
                        tenantId,
                        transferId,
                        1,
                        1,
                        FixedAssetTransferAuditAction.SubmittedForApproval,
                        cancellationToken: ct);

                var submission = submissionLogs.FirstOrDefault();

                if (submission is null)
                    throw new InvalidOperationException(
                        "Transfer submission audit record was not found.");

                if (submission.PerformedByUserId == userId)
                    throw new InvalidOperationException(
                        "The user who submitted the transfer cannot reject it.");

                transfer.Reject(rejectionReason);

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.Rejected,
                    performedByUserId: userId,
                    reason: rejectionReason,
                    previousCompanyId: transfer.FromCompanyId,
                    newCompanyId: transfer.ToCompanyId,
                    previousAccountingBookId: transfer.FromAccountingBookId,
                    newAccountingBookId: transfer.ToAccountingBookId,
                    previousCategoryId: transfer.FromCategoryId,
                    newCategoryId: transfer.ToCategoryId);

                await _auditLogRepository.AddAsync(auditLog, ct);

                await _transferRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}


using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class ApproveFixedAssetTransferService
{
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveFixedAssetTransferService(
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
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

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
                        "The user who submitted the transfer cannot approve it.");

                transfer.Approve();

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.Approved,
                    performedByUserId: userId,
                    reason: transfer.Reason,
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

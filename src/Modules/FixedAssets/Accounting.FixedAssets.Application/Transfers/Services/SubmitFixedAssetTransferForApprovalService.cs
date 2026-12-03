
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class SubmitFixedAssetTransferForApprovalService
{
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitFixedAssetTransferForApprovalService(
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            transferId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, transfer and user IDs are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync<Guid>(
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

                transfer.SubmitForApproval();

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId,
                    transfer.Id,
                    FixedAssetTransferAuditAction.SubmittedForApproval,
                    userId,
                    "Transfer submitted for approval.");

                await _auditRepository.AddAsync(auditLog, ct);

                await _transferRepository.SaveChangesAsync(ct);

                return transfer.Id;
            },
            cancellationToken);
    }
}

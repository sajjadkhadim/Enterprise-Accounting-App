
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class UpdateFixedAssetTransferService
{
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFixedAssetTransferService(
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _categoryRepository = categoryRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        Guid userId,
        UpdateFixedAssetTransferRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (request.ToCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Destination asset category is required.");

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

                if (!transfer.ToAccountingBookId.HasValue)
                    throw new InvalidOperationException(
                        "Destination accounting book is required.");

                var category = await _categoryRepository.GetByIdAsync(
                    tenantId,
                    transfer.ToCompanyId,
                    transfer.ToAccountingBookId.Value,
                    request.ToCategoryId,
                    ct);

                if (category is null)
                    throw new InvalidOperationException(
                        "Destination asset category was not found.");

                if (!category.IsActive)
                    throw new InvalidOperationException(
                        "Destination asset category is inactive.");

                var previousCategoryId = transfer.ToCategoryId;

                transfer.UpdateDestinationCategory(category.Id);

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.DestinationCategoryUpdated,
                    performedByUserId: userId,
                    reason: transfer.Reason,
                    previousCompanyId: transfer.FromCompanyId,
                    newCompanyId: transfer.ToCompanyId,
                    previousAccountingBookId: transfer.FromAccountingBookId,
                    newAccountingBookId: transfer.ToAccountingBookId,
                    previousCategoryId: previousCategoryId,
                    newCategoryId: category.Id);

                await _auditLogRepository.AddAsync(auditLog, ct);

                await _transferRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}


using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class CreateFixedAssetTransferService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IFixedAssetTransferAccountingBookRepository _accountingBookRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;
    private readonly IFixedAssetIntercompanySettingsRepository _intercompanySettingsRepository;
    private readonly IFixedAssetTransferAccountRepository _accountRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFixedAssetTransferService(
        IFixedAssetRepository assetRepository,
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IFixedAssetTransferAccountingBookRepository accountingBookRepository,
        IFixedAssetDepreciationRepository depreciationRepository,
        IFixedAssetIntercompanySettingsRepository intercompanySettingsRepository,
        IFixedAssetTransferAccountRepository accountRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _transferRepository = transferRepository;
        _categoryRepository = categoryRepository;
        _accountingBookRepository = accountingBookRepository;
        _depreciationRepository = depreciationRepository;
        _intercompanySettingsRepository = intercompanySettingsRepository;
        _accountRepository = accountRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<FixedAssetTransferResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetTransferRequest request,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        return _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                if (request.FromCompanyId != companyId)
                    throw new InvalidOperationException(
                        "The source company must match the current company.");

                if (request.ToCompanyId == Guid.Empty ||
                    request.ToCompanyId == companyId)
                {
                    throw new ArgumentException(
                        "A valid destination company different from the source company is required.");
                }

                if (request.ToAccountingBookId is null ||
                    request.ToAccountingBookId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "Destination accounting book is required.");
                }

                if (request.ToCategoryId is null ||
                    request.ToCategoryId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "Destination fixed asset category is required.");
                }

                if (!Enum.IsDefined(request.ValuationMethod))
                    throw new ArgumentException(
                        "Invalid transfer valuation method.");

                var destinationBookId = request.ToAccountingBookId.Value;
                var destinationCategoryId = request.ToCategoryId.Value;

                var destinationBookExists =
                    await _accountingBookRepository.ExistsActiveAsync(
                        tenantId,
                        request.ToCompanyId,
                        destinationBookId,
                        ct);

                if (!destinationBookExists)
                    throw new InvalidOperationException(
                        "The destination accounting book was not found, is inactive, or does not belong to the destination company.");

                var sourceSettings =
                    await _intercompanySettingsRepository.GetByCompanyAndBookAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        ct);

                if (sourceSettings is null || !sourceSettings.IsActive)
                    throw new InvalidOperationException(
                        "Active intercompany settings must be configured for the source company and accounting book.");

                var destinationSettings =
                    await _intercompanySettingsRepository.GetByCompanyAndBookAsync(
                        tenantId,
                        request.ToCompanyId,
                        destinationBookId,
                        ct);

                if (destinationSettings is null || !destinationSettings.IsActive)
                    throw new InvalidOperationException(
                        "Active intercompany settings must be configured for the destination company and accounting book.");

                var sourceDueFromValid =
                    await _accountRepository.IsValidPostingAccountAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        sourceSettings.DueFromAccountId,
                        ct);

                if (!sourceDueFromValid)
                    throw new InvalidOperationException(
                        "The source company's due-from account is inactive, invalid, or not a posting account.");

                var sourceDueToValid =
                    await _accountRepository.IsValidPostingAccountAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        sourceSettings.DueToAccountId,
                        ct);

                if (!sourceDueToValid)
                    throw new InvalidOperationException(
                        "The source company's due-to account is inactive, invalid, or not a posting account.");

                var destinationDueFromValid =
                    await _accountRepository.IsValidPostingAccountAsync(
                        tenantId,
                        request.ToCompanyId,
                        destinationBookId,
                        destinationSettings.DueFromAccountId,
                        ct);

                if (!destinationDueFromValid)
                    throw new InvalidOperationException(
                        "The destination company's due-from account is inactive, invalid, or not a posting account.");

                var destinationDueToValid =
                    await _accountRepository.IsValidPostingAccountAsync(
                        tenantId,
                        request.ToCompanyId,
                        destinationBookId,
                        destinationSettings.DueToAccountId,
                        ct);

                if (!destinationDueToValid)
                    throw new InvalidOperationException(
                        "The destination company's due-to account is inactive, invalid, or not a posting account.");

                var destinationCategory =
                    await _categoryRepository.GetByIdAsync(
                        tenantId,
                        request.ToCompanyId,
                        destinationBookId,
                        destinationCategoryId,
                        ct);

                if (destinationCategory is null)
                    throw new InvalidOperationException(
                        "The destination fixed asset category was not found or does not belong to the destination company and accounting book.");

                if (!destinationCategory.IsActive)
                    throw new InvalidOperationException(
                        "The destination fixed asset category is inactive.");

                var asset = await _assetRepository.GetForUpdateAsync(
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
                        "Only active or fully depreciated assets can be transferred.");
                }

                if (request.FromAccountingBookId.HasValue &&
                    request.FromAccountingBookId.Value != accountingBookId)
                {
                    throw new InvalidOperationException(
                        "The source accounting book must match the current accounting book.");
                }

                if (request.TransferDate < asset.AcquisitionDate)
                    throw new InvalidOperationException(
                        "Transfer date cannot be earlier than the asset acquisition date.");

                if (asset.CapitalizationDate.HasValue &&
                    request.TransferDate < asset.CapitalizationDate.Value)
                {
                    throw new InvalidOperationException(
                        "Transfer date cannot be earlier than the asset capitalization date.");
                }

                var hasActiveTransfer =
                    await _transferRepository.HasActiveTransferAsync(
                        tenantId,
                        asset.Id,
                        ct);

                if (hasActiveTransfer)
                    throw new InvalidOperationException(
                        "This asset already has a draft or posted transfer.");

                var hasDepreciationAfterTransferDate =
                    await _depreciationRepository.HasRecordsAfterDateAsync(
                        tenantId,
                        asset.Id,
                        request.TransferDate,
                        ct);

                if (hasDepreciationAfterTransferDate)
                    throw new InvalidOperationException(
                        "The asset cannot be transferred because depreciation records exist after the proposed transfer date.");

                var transfer = new FixedAssetTransfer(
                    tenantId,
                    companyId,
                    accountingBookId,
                    asset.Id,
                    request.FromCompanyId,
                    request.ToCompanyId,
                    request.TransferDate,
                    request.FromAccountingBookId,
                    request.ToAccountingBookId,
                    request.ToCategoryId,
                    request.Reason,
                    asset.CategoryId,
                    request.ValuationMethod,
                    request.TransferValue);

                await _transferRepository.AddAsync(transfer, ct);

                var auditLog = new FixedAssetTransferAuditLog(
                    tenantId: tenantId,
                    transferId: transfer.Id,
                    action: FixedAssetTransferAuditAction.Created,
                    performedByUserId: userId,
                    reason: transfer.Reason,
                    previousCompanyId: companyId,
                    newCompanyId: request.ToCompanyId,
                    previousAccountingBookId: accountingBookId,
                    newAccountingBookId: destinationBookId,
                    previousCategoryId: asset.CategoryId,
                    newCategoryId: destinationCategoryId);

                await _auditLogRepository.AddAsync(auditLog, ct);

                await _transferRepository.SaveChangesAsync(ct);

                return new FixedAssetTransferResponse(
                    transfer.Id,
                    transfer.FixedAssetId,
                    transfer.FromCompanyId,
                    transfer.ToCompanyId,
                    transfer.FromAccountingBookId,
                    transfer.ToAccountingBookId,
                    transfer.ToCategoryId,
                    transfer.TransferDate,
                    transfer.Reason,
                    transfer.Status,
                    transfer.JournalEntryId,
                    transfer.SourceJournalEntryId,
                    transfer.DestinationJournalEntryId,
                    transfer.SourceReversalJournalEntryId,
                    transfer.DestinationReversalJournalEntryId,
                    transfer.CreatedAtUtc,
                    transfer.PostedAtUtc,
                    transfer.ReversedAtUtc,
                    transfer.CancelledAtUtc,
                    transfer.ValuationMethod,
                    transfer.TransferValue);
            },
            cancellationToken);
    }
}

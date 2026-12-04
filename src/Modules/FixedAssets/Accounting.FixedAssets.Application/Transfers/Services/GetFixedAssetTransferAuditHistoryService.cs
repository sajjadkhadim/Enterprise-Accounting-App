
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class GetFixedAssetTransferAuditHistoryService
{
    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;

    public GetFixedAssetTransferAuditHistoryService(
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository)
    {
        _transferRepository = transferRepository;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<PagedFixedAssetTransferAuditHistoryResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        int page = 1,
        int pageSize = 20,
        FixedAssetTransferAuditAction? action = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be between 1 and 100.");

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            throw new ArgumentException("From date cannot be later than to date.");

        if (action.HasValue && !Enum.IsDefined(action.Value))
            throw new ArgumentException("Invalid audit action.");

        var transfer = await _transferRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            transferId,
            cancellationToken);

        if (transfer is null)
            throw new InvalidOperationException("Fixed asset transfer was not found.");

        var (items, totalCount) = await _auditLogRepository.GetByTransferIdAsync(
            tenantId,
            transferId,
            page,
            pageSize,
            action,
            fromDate,
            toDate,
            cancellationToken);

        var responses = items.Select(x => new FixedAssetTransferAuditLogResponse(
                x.Id,
                x.TransferId,
                x.Action,
                x.PerformedByUserId,
                x.PerformedAtUtc,
                x.Reason,
                x.PreviousCompanyId,
                x.NewCompanyId,
                x.PreviousAccountingBookId,
                x.NewAccountingBookId,
                x.PreviousCategoryId,
                x.NewCategoryId,
                x.SourceJournalEntryId,
                x.DestinationJournalEntryId,
                x.SourceReversalJournalEntryId,
                x.DestinationReversalJournalEntryId,
                x.PreviousValuationMethod,
                x.NewValuationMethod,
                x.PreviousTransferValue,
                x.NewTransferValue))
            .ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedFixedAssetTransferAuditHistoryResponse(
            responses,
            page,
            pageSize,
            totalCount,
            totalPages);
    }
}

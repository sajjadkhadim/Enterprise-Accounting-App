using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record FixedAssetTransferAuditLogResponse(
    Guid Id,
    Guid TransferId,
    FixedAssetTransferAuditAction Action,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    string? Reason,
    Guid? PreviousCompanyId,
    Guid? NewCompanyId,
    Guid? PreviousAccountingBookId,
    Guid? NewAccountingBookId,
    Guid? PreviousCategoryId,
    Guid? NewCategoryId,
    Guid? SourceJournalEntryId,
    Guid? DestinationJournalEntryId,
    Guid? SourceReversalJournalEntryId,
    Guid? DestinationReversalJournalEntryId,
    FixedAssetTransferValuationMethod? PreviousValuationMethod,
    FixedAssetTransferValuationMethod? NewValuationMethod,
    decimal? PreviousTransferValue,
    decimal? NewTransferValue);

using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record FixedAssetTransferResponse(
    Guid Id,
    Guid FixedAssetId,
    Guid FromCompanyId,
    Guid ToCompanyId,
    Guid? FromAccountingBookId,
    Guid? ToAccountingBookId,
    Guid? ToCategoryId,
    DateOnly TransferDate,
    string? Reason,
    FixedAssetTransferStatus Status,
    Guid? JournalEntryId,
    Guid? SourceJournalEntryId,
    Guid? DestinationJournalEntryId,
    Guid? SourceReversalJournalEntryId,
    Guid? DestinationReversalJournalEntryId,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc,
    DateTime? ReversedAtUtc,
    DateTime? CancelledAtUtc,
    FixedAssetTransferValuationMethod ValuationMethod,
    decimal? TransferValue);

using Accounting.FixedAssets.Domain.Assets.Enums;

namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record FixedAssetTransferResponse(
    Guid Id,
    Guid FixedAssetId,
    Guid FromCompanyId,
    Guid ToCompanyId,
    Guid? FromAccountingBookId,
    Guid? ToAccountingBookId,
    DateOnly TransferDate,
    string? Reason,
    FixedAssetStatus Status,
    Guid? JournalEntryId,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc);
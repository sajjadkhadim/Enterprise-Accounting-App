
namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record CreateFixedAssetTransferRequest(
    Guid FixedAssetId,
    Guid FromCompanyId,
    Guid ToCompanyId,
    DateOnly TransferDate,
    Guid? FromAccountingBookId,
    Guid? ToAccountingBookId,
    Guid? ToCategoryId,
    string? Reason);

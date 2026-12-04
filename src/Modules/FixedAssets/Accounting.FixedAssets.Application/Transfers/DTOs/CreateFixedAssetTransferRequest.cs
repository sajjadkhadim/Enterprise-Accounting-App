
using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record CreateFixedAssetTransferRequest(
    Guid FixedAssetId,
    Guid FromCompanyId,
    Guid ToCompanyId,
    DateOnly TransferDate,
    Guid? FromAccountingBookId,
    Guid? ToAccountingBookId,
    Guid? ToCategoryId,
    string? Reason)
{
    public FixedAssetTransferValuationMethod ValuationMethod { get; init; } = FixedAssetTransferValuationMethod.NetBookValue;

    public decimal? TransferValue { get; init; }
}

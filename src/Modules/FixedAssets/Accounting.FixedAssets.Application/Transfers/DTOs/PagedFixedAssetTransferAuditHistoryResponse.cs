
namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record PagedFixedAssetTransferAuditHistoryResponse(
    IReadOnlyList<FixedAssetTransferAuditLogResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

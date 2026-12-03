
namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record AssetRevaluationAuditHistoryResponse(
    Guid RevaluationId,
    IReadOnlyList<AssetRevaluationAuditLogResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);


namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetRegisterResponse(
    IReadOnlyList<FixedAssetRegisterItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Application.Retirement.DTOs;

public sealed record FixedAssetRetirementReportResponse(
    int TotalRetirements,
    decimal TotalDecommissioningCost,
    string CurrencyCode,
    IReadOnlyList<FixedAssetRetirementReasonSummary> ByReason,
    IReadOnlyList<FixedAssetRetirementStatusSummary> ByStatus);

public sealed record FixedAssetRetirementReasonSummary(
    AssetRetirementReason Reason,
    int Count,
    decimal TotalDecommissioningCost);

public sealed record FixedAssetRetirementStatusSummary(
    AssetRetirementStatus Status,
    int Count,
    decimal TotalDecommissioningCost);
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipCapitalizationAuditReportResponse(
    Guid ProjectId,
    string ProjectCode,
    string ProjectName,
    decimal TotalAccumulatedCost,
    string CurrencyCode,
    string ProjectStatus,
    IReadOnlyList<FixedAssetCipCostReportResponse> Costs,
    IReadOnlyList<FixedAssetCipCapitalizationApprovalResponse> Approvals);
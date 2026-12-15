namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPeriodCloseDashboardResponse(
    int TotalPeriods,
    int ClosedPeriods,
    int ReopenedPeriods,
    int ReclosedPeriods,
    int PendingReopeningRequests,
    int ApprovedReopeningRequests,
    int RejectedReopeningRequests,
    decimal TotalAccumulatedCost,
    string CurrencyCode,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipPeriodCloseResponse> RecentClosures);
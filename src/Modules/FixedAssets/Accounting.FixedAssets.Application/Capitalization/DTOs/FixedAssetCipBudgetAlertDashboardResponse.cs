namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetAlertDashboardResponse(
    int TotalAlerts,
    int ThresholdAlerts,
    int OverBudgetAlerts,
    int AcknowledgedAlerts,
    int UnacknowledgedAlerts,
    DateTime GeneratedAtUtc,
    IReadOnlyList<FixedAssetCipBudgetAlertResponse> RecentAlerts);
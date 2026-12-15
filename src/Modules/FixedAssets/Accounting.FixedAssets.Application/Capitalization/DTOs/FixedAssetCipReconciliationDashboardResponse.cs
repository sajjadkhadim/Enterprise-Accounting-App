
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipReconciliationDashboardResponse(
    int TotalProjects,
    int OpenProjects,
    int CompletedProjects,
    int PendingApprovalProjects,
    int ApprovedProjects,
    int CapitalizedProjects,
    int ReconciledProjects,
    int UnreconciledProjects,
    decimal TotalAccumulatedCost,
    decimal TotalApprovedCapitalizationAmount,
    decimal TotalCapitalizedAssetCost,
    IReadOnlyDictionary<string, decimal> AccumulatedCostByCurrency,
    DateTime GeneratedAtUtc);

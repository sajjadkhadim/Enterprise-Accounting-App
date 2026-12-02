namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankReconciliationPerformanceDashboardResponse(
    BankReconciliationDashboardResponse Summary,
    IReadOnlyList<BankAccountReconciliationSummaryResponse> BankAccountRankings,
    IReadOnlyList<BankReconciliationMonthlyTrendResponse> MonthlyTrends,
    IReadOnlyList<BankAccountMonthlyReconciliationTrendResponse> BankAccountMonthlyTrends);
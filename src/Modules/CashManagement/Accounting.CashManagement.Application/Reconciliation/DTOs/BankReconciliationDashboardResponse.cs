namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankReconciliationDashboardResponse(
    int TotalStatements,
    int ReconciledStatements,
    int PartiallyReconciledStatements,
    int UnreconciledStatements,
    int CancelledStatements,
    int TotalLines,
    int MatchedLines,
    int UnmatchedLines,
    int ReconciledLines,
    int IgnoredLines,
    decimal ReconciliationCompletionPercentage,
    IReadOnlyList<BankReconciliationCurrencySummary> CurrencySummaries);

public sealed record BankReconciliationCurrencySummary(
    string CurrencyCode,
    decimal TotalOpeningBalance,
    decimal TotalStatementClosingBalance,
    decimal TotalCalculatedClosingBalance,
    decimal TotalDifference,
    int StatementCount);
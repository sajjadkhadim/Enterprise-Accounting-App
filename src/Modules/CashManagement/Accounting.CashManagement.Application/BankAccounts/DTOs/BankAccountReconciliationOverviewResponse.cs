namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountReconciliationOverviewResponse(
    Guid BankAccountId,
    string AccountName,
    string CurrencyCode,
    DateOnly? LastReconciledStatementDate,
    int TotalStatementLines,
    int MatchedLines,
    int UnmatchedLines,
    int IgnoredLines,
    decimal ReconciliationPercentage,
    int OutstandingExceptionCount);
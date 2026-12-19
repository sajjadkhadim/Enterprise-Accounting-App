namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankReconciliationReportResponse(
    Guid BankStatementId,
    string StatementNumber,
    Guid BankAccountId,
    DateOnly StatementDate,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    int Status,
    string CurrencyCode,
    decimal OpeningBalance,
    decimal StatementClosingBalance,
    decimal CalculatedClosingBalance,
    decimal Difference,
    int TotalLines,
    int MatchedLines,
    int SupplierPaymentMatchedLines,
    int PotentialSupplierPaymentLines,
    int UnmatchedLines,
    int ReconciledLines,
    int IgnoredLines,
    DateTime? ReconciledAtUtc);
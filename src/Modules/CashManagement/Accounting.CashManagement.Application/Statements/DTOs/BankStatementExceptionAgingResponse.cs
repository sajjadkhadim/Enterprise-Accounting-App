namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementExceptionAgingResponse(
    Guid BankStatementId,
    string StatementNumber,
    Guid BankStatementLineId,
    int LineNumber,
    DateOnly TransactionDate,
    string Description,
    string? Reference,
    decimal Debit,
    decimal Credit,
    string CurrencyCode,
    string Status,
    int AgeInDays,
    string AgingLevel,
    string? IgnoreReason,
    Guid? ResolvedByUserId,
    DateTime? ResolvedAtUtc);
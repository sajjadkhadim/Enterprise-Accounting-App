
using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid BankAccountId,
    string StatementNumber,
    DateOnly StatementDate,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal OpeningBalance,
    decimal ClosingBalance,
    string CurrencyCode,
    BankStatementStatus Status,
    string? SourceFileName,
    string? Notes,
    int LineCount,
    int MatchedLineCount,
    int UnmatchedLineCount,
    DateTime CreatedAtUtc);


namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record CreateBankStatementRequest(
    Guid BankAccountId,
    string StatementNumber,
    DateOnly StatementDate,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal OpeningBalance,
    decimal ClosingBalance,
    string CurrencyCode,
    string? SourceFileName,
    string? Notes);

using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record ReconcileBankStatementResponse(
    Guid Id,
    string StatementNumber,
    BankStatementStatus Status,
    int TotalLines,
    int ReconciledLines,
    int IgnoredLines,
    decimal OpeningBalance,
    decimal ClosingBalance,
    decimal CalculatedClosingBalance,
    decimal Difference);
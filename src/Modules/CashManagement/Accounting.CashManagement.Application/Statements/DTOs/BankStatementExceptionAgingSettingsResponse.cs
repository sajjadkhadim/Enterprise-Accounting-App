namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementExceptionAgingSettingsResponse(
    Guid Id,
    Guid AccountingBookId,
    int WarningAfterDays,
    int CriticalAfterDays,
    int OverdueAfterDays,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
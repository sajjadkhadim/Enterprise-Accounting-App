namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record UpdateBankStatementExceptionAgingSettingsRequest(
    int WarningAfterDays,
    int CriticalAfterDays,
    int OverdueAfterDays);
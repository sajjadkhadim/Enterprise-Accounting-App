namespace Accounting.CashManagement.Application.Reconciliation.DTOs;

public sealed record BankReconciliationAuditLogResponse(
    Guid Id,
    Guid BankStatementId,
    string StatementNumber,
    string Action,
    int PreviousStatus,
    int NewStatus,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    decimal OpeningBalance,
    decimal StatementClosingBalance,
    decimal CalculatedClosingBalance,
    decimal Difference,
    bool BalanceDifferenceConfirmed);
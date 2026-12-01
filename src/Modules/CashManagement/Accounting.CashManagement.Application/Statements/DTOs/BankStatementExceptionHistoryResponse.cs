namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementExceptionHistoryResponse(
    Guid Id,
    Guid BankStatementId,
    Guid BankStatementLineId,
    string Action,
    string Reason,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc);
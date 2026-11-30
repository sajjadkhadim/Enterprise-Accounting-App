namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record ReconcileBankStatementRequest(
    bool ConfirmBalanceDifference = false);
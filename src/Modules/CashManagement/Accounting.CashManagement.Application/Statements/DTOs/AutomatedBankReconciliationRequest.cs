namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record AutomatedBankReconciliationRequest(
    int DateToleranceDays = 3);
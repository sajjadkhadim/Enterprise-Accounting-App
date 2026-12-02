namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record SubmitBankStatementForApprovalRequest(
    string? Comments);
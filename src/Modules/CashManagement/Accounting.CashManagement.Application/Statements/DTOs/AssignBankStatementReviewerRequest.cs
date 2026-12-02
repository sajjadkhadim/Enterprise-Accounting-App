namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record AssignBankStatementReviewerRequest(
    Guid ReviewerUserId,
    string? Reason);
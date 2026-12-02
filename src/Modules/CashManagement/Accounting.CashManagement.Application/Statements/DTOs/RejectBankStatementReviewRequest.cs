namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record RejectBankStatementReviewRequest(
    string Reason);
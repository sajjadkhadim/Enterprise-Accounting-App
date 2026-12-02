namespace Accounting.CashManagement.Domain.Statements.Enums;

public enum BankStatementReviewAction
{
    ReviewerAssigned = 1,
    SubmittedForApproval = 2,
    Approved = 3,
    Rejected = 4
}
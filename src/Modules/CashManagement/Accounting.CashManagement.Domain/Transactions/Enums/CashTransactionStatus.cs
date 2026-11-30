namespace Accounting.CashManagement.Domain.Transactions.Enums;

public enum CashTransactionStatus
{
    Draft = 1,
    Posted = 2,
    Voided = 3,
    Reversed = 4,
    PendingApproval = 5
}
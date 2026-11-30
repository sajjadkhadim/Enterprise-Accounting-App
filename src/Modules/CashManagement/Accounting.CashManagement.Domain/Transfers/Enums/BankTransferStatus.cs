
namespace Accounting.CashManagement.Domain.Transfers.Enums;

public enum BankTransferStatus
{
    Draft = 1,
    PendingApproval = 2,
    Posted = 3,
    Voided = 4,
    Reversed = 5
}

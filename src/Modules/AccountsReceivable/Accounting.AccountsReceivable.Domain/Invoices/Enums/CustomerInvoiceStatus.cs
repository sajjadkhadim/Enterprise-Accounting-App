
namespace Accounting.AccountsReceivable.Domain.Invoices.Enums;

public enum CustomerInvoiceStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Posted = 4,
    PartiallyPaid = 5,
    Paid = 6,
    Overdue = 7,
    Rejected = 8,
    Voided = 9
}

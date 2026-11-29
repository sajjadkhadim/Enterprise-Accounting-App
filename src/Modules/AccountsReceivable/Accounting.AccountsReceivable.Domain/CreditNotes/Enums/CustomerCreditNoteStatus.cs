namespace Accounting.AccountsReceivable.Domain.CreditNotes.Enums;

public enum CustomerCreditNoteStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Posted = 4,
    PartiallyApplied = 5,
    Applied = 6,
    Rejected = 7,
    Voided = 8
}
namespace Accounting.AccountsPayable.Domain.CreditNotes.Enums;

public enum SupplierCreditNoteStatus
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
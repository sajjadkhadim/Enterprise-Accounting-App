namespace Accounting.Purchasing.Domain.Invoices.Enums;

public enum SupplierInvoiceStatus
{
    Draft = 1,
    Submitted = 2,
    UnderReview = 3,
    Matched = 4,
    PartiallyMatched = 5,
    Rejected = 6,
    Approved = 7,
    Posted = 8,
    Cancelled = 9
}
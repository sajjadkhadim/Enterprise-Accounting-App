namespace Accounting.AccountsReceivable.Application.CreditNotes.DTOs;

public class ApplyCustomerCreditNoteRequest
{
    public Guid CustomerInvoiceId { get; set; }

    public decimal Amount { get; set; }
}
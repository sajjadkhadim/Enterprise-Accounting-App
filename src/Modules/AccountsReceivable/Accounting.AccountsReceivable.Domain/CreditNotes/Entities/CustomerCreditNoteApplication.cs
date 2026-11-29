namespace Accounting.AccountsReceivable.Domain.CreditNotes.Entities;

public class CustomerCreditNoteApplication
{
    public Guid Id { get; private set; }

    public Guid CustomerCreditNoteId { get; private set; }

    public Guid CustomerInvoiceId { get; private set; }

    public decimal Amount { get; private set; }

    public DateTime AppliedAtUtc { get; private set; }

    private CustomerCreditNoteApplication()
    {
    }

    public CustomerCreditNoteApplication(
        Guid customerInvoiceId,
        decimal amount)
    {
        if (customerInvoiceId == Guid.Empty)
            throw new ArgumentException("Customer invoice ID is required.");

        if (amount <= 0)
            throw new ArgumentException("Application amount must be greater than zero.");

        Id = Guid.NewGuid();
        CustomerInvoiceId = customerInvoiceId;
        Amount = Math.Round(amount, 2);
        AppliedAtUtc = DateTime.UtcNow;
    }

    internal void SetCustomerCreditNoteId(Guid customerCreditNoteId)
    {
        if (customerCreditNoteId == Guid.Empty)
            throw new ArgumentException("Customer credit note ID is required.");

        CustomerCreditNoteId = customerCreditNoteId;
    }
}
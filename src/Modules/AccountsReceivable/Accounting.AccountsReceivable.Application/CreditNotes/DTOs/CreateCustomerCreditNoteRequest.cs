namespace Accounting.AccountsReceivable.Application.CreditNotes.DTOs;

public class CreateCustomerCreditNoteRequest
{
    public Guid AccountingBookId { get; set; }

    public Guid CustomerId { get; set; }

    public string CreditNoteNumber { get; set; } = string.Empty;

    public string? CustomerReferenceNumber { get; set; }

    public DateOnly CreditNoteDate { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public List<CreateCustomerCreditNoteLineRequest> Lines { get; set; } = [];
}

public class CreateCustomerCreditNoteLineRequest
{
    public Guid AccountId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TaxRate { get; set; }
}
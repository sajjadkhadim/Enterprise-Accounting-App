namespace Accounting.AccountsReceivable.Application.CreditNotes.DTOs;

public class CustomerCreditNoteResponse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid AccountingBookId { get; set; }

    public Guid CustomerId { get; set; }

    public string CreditNoteNumber { get; set; } = string.Empty;

    public string? CustomerReferenceNumber { get; set; }

    public DateOnly CreditNoteDate { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public int Status { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TaxTotal { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal AppliedAmount { get; set; }

    public decimal UnappliedAmount { get; set; }

    public Guid? JournalEntryId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public List<CustomerCreditNoteLineResponse> Lines { get; set; } = [];

    public List<CustomerCreditNoteApplicationResponse> Applications { get; set; } = [];
}

public class CustomerCreditNoteLineResponse
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TaxRate { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal Total { get; set; }
}

public class CustomerCreditNoteApplicationResponse
{
    public Guid Id { get; set; }

    public Guid CustomerInvoiceId { get; set; }

    public decimal Amount { get; set; }

    public DateTime AppliedAtUtc { get; set; }
}
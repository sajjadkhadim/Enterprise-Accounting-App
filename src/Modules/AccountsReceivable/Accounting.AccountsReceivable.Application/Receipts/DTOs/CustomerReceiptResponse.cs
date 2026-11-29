
using Accounting.AccountsReceivable.Domain.Receipts.Enums;

namespace Accounting.AccountsReceivable.Application.Receipts.DTOs;

public sealed class CustomerReceiptResponse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid AccountingBookId { get; set; }

    public Guid CustomerId { get; set; }

    public string ReceiptNumber { get; set; } = string.Empty;

    public DateOnly ReceiptDate { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public Guid BankAccountId { get; set; }

    public CustomerReceiptMethod ReceiptMethod { get; set; }

    public CustomerReceiptStatus Status { get; set; }

    public decimal TotalAmount { get; set; }

    public Guid? JournalEntryId { get; set; }

    public Guid? ReversalJournalEntryId { get; set; }

    public DateTime? ReversedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public List<CustomerReceiptAllocationResponse> Allocations { get; set; } = [];
}

public sealed class CustomerReceiptAllocationResponse
{
    public Guid Id { get; set; }

    public Guid CustomerInvoiceId { get; set; }

    public decimal Amount { get; set; }
}

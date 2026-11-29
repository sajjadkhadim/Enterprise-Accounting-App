
using Accounting.AccountsReceivable.Domain.Receipts.Enums;

namespace Accounting.AccountsReceivable.Application.Receipts.DTOs;

public sealed class CreateCustomerReceiptRequest
{
    public Guid AccountingBookId { get; set; }

    public Guid CustomerId { get; set; }

    public string ReceiptNumber { get; set; } = string.Empty;

    public DateOnly ReceiptDate { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public Guid BankAccountId { get; set; }

    public CustomerReceiptMethod ReceiptMethod { get; set; }

    public List<CustomerReceiptAllocationRequest> Allocations { get; set; } = [];
}

public sealed class CustomerReceiptAllocationRequest
{
    public Guid CustomerInvoiceId { get; set; }

    public decimal Amount { get; set; }
}

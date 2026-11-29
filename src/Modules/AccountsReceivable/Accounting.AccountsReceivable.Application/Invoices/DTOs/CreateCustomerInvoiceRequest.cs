
namespace Accounting.AccountsReceivable.Application.Invoices.DTOs;

public sealed record CreateCustomerInvoiceRequest(
    Guid AccountingBookId,
    Guid CustomerId,
    string InvoiceNumber,
    string? CustomerReferenceNumber,
    DateOnly InvoiceDate,
    DateOnly DueDate,
    string CurrencyCode,
    List<CreateCustomerInvoiceLineRequest> Lines);

public sealed record CreateCustomerInvoiceLineRequest(
    Guid AccountId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate);

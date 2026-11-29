
using Accounting.AccountsReceivable.Domain.Invoices.Enums;

namespace Accounting.AccountsReceivable.Application.Invoices.DTOs;

public sealed record CustomerInvoiceResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid CustomerId,
    string InvoiceNumber,
    string? CustomerReferenceNumber,
    DateOnly InvoiceDate,
    DateOnly DueDate,
    string CurrencyCode,
    CustomerInvoiceStatus Status,
    decimal Subtotal,
    decimal TaxTotal,
    decimal TotalAmount,
    Guid? JournalEntryId,
    DateTime CreatedAtUtc,
    List<CustomerInvoiceLineResponse> Lines);

public sealed record CustomerInvoiceLineResponse(
    Guid Id,
    Guid AccountId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal Subtotal,
    decimal TaxAmount,
    decimal Total);

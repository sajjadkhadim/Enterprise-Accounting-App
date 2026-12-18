namespace Accounting.Purchasing.Application.Invoices.DTOs;

public sealed record CreateSupplierInvoiceRequest(
    Guid SupplierId,
    string InvoiceNumber,
    DateTime InvoiceDateUtc,
    string CurrencyCode,
    Guid CreatedByUserId,
    Guid? PurchaseOrderId = null,
    DateTime? DueDateUtc = null,
    string? SupplierReference = null,
    string? Notes = null,
    List<CreateSupplierInvoiceLineRequest>? Lines = null);
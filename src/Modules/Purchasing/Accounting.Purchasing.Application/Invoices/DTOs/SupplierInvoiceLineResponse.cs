namespace Accounting.Purchasing.Application.Invoices.DTOs;

public sealed record SupplierInvoiceLineResponse(
    Guid Id,
    int LineNumber,
    Guid? PurchaseOrderLineId,
    Guid? InventoryItemId,
    Guid? AccountId,
    string ItemDescription,
    string? ItemCode,
    decimal InvoicedQuantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercentage,
    decimal TaxPercentage,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TaxAmount,
    decimal LineTotal);
namespace Accounting.Purchasing.Application.Invoices.DTOs;

public sealed record CreateSupplierInvoiceLineRequest(
    int LineNumber,
    string ItemDescription,
    decimal InvoicedQuantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercentage = 0,
    decimal TaxPercentage = 0,
    Guid? PurchaseOrderLineId = null,
    Guid? InventoryItemId = null,
    Guid? AccountId = null,
    string? ItemCode = null);
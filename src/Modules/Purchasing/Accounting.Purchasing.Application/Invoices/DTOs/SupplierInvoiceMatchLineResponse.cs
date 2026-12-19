namespace Accounting.Purchasing.Application.Invoices.DTOs;

public sealed record SupplierInvoiceMatchLineResponse(
    Guid SupplierInvoiceLineId,
    Guid PurchaseOrderLineId,
    Guid InventoryItemId,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal PreviouslyInvoicedQuantity,
    decimal CurrentInvoicedQuantity,
    decimal RemainingReceivableQuantity,
    decimal PurchaseOrderUnitPrice,
    decimal InvoiceUnitPrice,
    decimal QuantityVariance,
    decimal UnitPriceVariance,
    bool IsMatched,
    string? Discrepancy);
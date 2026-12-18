namespace Accounting.Purchasing.Application.PurchaseOrders.DTOs;

public sealed record CreatePurchaseOrderRequest(
    Guid SupplierId,
    string PurchaseOrderNumber,
    DateTime PurchaseOrderDateUtc,
    string CurrencyCode,
    IReadOnlyList<CreatePurchaseOrderLineRequest> Lines,
    Guid? RequestForQuotationId = null,
    Guid? SupplierQuotationId = null,
    DateTime? ExpectedDeliveryDateUtc = null,
    string? PaymentTerms = null,
    string? DeliveryTerms = null,
    string? ShippingAddress = null,
    string? Notes = null);

public sealed record CreatePurchaseOrderLineRequest(
    int LineNumber,
    string ItemDescription,
    decimal OrderedQuantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercentage = 0,
    decimal TaxPercentage = 0,
    string? ItemCode = null,
    DateTime? ExpectedDeliveryDateUtc = null,
    string? Notes = null,
    Guid? InventoryItemId = null);
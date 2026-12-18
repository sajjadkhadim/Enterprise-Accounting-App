namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record CreateSupplierQuotationLineRequest(
    int LineNumber,
    string ItemDescription,
    string? ItemCode,
    decimal QuotedQuantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercentage = 0,
    decimal TaxPercentage = 0,
    DateTime? ExpectedDeliveryDateUtc = null,
    string? Notes = null);
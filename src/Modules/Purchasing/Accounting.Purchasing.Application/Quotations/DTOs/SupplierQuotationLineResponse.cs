namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record SupplierQuotationLineResponse(
    Guid Id,
    int LineNumber,
    string ItemDescription,
    string? ItemCode,
    decimal QuotedQuantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal DiscountPercentage,
    decimal GrossAmount,
    decimal DiscountAmount,
    decimal TaxableAmount,
    decimal TaxPercentage,
    decimal TaxAmount,
    decimal LineTotal,
    DateTime? ExpectedDeliveryDateUtc,
    string? Notes);
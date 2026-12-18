
namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record SupplierQuotationComparisonLineResponse(
    Guid Id,
    Guid SupplierQuotationId,
    Guid SupplierId,
    string SupplierName,
    string QuotationNumber,
    string CurrencyCode,
    decimal Subtotal,
    decimal TotalDiscount,
    decimal TotalTax,
    decimal GrandTotal,
    DateTime? ValidUntilUtc,
    string? PaymentTerms,
    string? DeliveryTerms,
    int? DeliveryLeadTimeDays,
    string? EvaluationNotes,
    bool IsRecommended);

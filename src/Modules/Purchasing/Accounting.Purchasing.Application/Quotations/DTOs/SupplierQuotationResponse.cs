namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record SupplierQuotationResponse(
    Guid Id,
    Guid CompanyId,
    Guid RequestForQuotationId,
    Guid RfqSupplierInvitationId,
    Guid SupplierId,
    string QuotationNumber,
    DateTime QuotationDateUtc,
    DateTime ValidUntilUtc,
    string CurrencyCode,
    string? PaymentTerms,
    string? DeliveryTerms,
    string? Notes,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? SubmittedAtUtc,
    decimal Subtotal,
    decimal TotalDiscount,
    decimal TotalTax,
    decimal GrandTotal,
    IReadOnlyList<SupplierQuotationLineResponse> Lines);
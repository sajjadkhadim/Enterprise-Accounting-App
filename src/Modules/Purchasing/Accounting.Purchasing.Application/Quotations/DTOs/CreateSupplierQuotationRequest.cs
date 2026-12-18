namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record CreateSupplierQuotationRequest(
    Guid RfqSupplierInvitationId,
    string QuotationNumber,
    DateTime QuotationDateUtc,
    DateTime ValidUntilUtc,
    string CurrencyCode,
    string? PaymentTerms,
    string? DeliveryTerms,
    string? Notes,
    IReadOnlyList<CreateSupplierQuotationLineRequest> Lines);
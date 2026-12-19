
namespace Accounting.Purchasing.Application.Invoices.DTOs;

public sealed record SupplierInvoiceMatchingAuditResponse(
    Guid Id,
    Guid SupplierInvoiceId,
    Guid PurchaseOrderId,
    string InvoiceNumber,
    string PurchaseOrderNumber,
    string CurrencyCode,
    decimal InvoiceGrandTotal,
    decimal PurchaseOrderTotal,
    decimal TotalAmountVariance,
    bool IsFullyMatched,
    int MatchedLineCount,
    int UnmatchedLineCount,
    Guid MatchedByUserId,
    DateTime MatchedAtUtc,
    IReadOnlyList<SupplierInvoiceMatchLineResponse> Lines);

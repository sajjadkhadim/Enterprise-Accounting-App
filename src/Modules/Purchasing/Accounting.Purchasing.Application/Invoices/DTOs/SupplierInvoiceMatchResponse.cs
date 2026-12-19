namespace Accounting.Purchasing.Application.Invoices.DTOs;

public sealed record SupplierInvoiceMatchResponse(
    Guid SupplierInvoiceId,
    string InvoiceNumber,
    Guid PurchaseOrderId,
    string PurchaseOrderNumber,
    string CurrencyCode,
    decimal InvoiceGrandTotal,
    decimal PurchaseOrderTotal,
    decimal TotalAmountVariance,
    bool IsFullyMatched,
    int MatchedLineCount,
    int UnmatchedLineCount,
    DateTime MatchedAtUtc,
    IReadOnlyList<SupplierInvoiceMatchLineResponse> Lines,
    IReadOnlyList<string> Discrepancies);
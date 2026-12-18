
namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record CreateSupplierQuotationComparisonRequest(
    Guid RequestForQuotationId,
    string ComparisonNumber,
    DateTime ComparisonDateUtc,
    IReadOnlyList<CreateSupplierQuotationComparisonLineRequest> Lines,
    string? Notes);

public sealed record CreateSupplierQuotationComparisonLineRequest(
    Guid SupplierQuotationId,
    int? DeliveryLeadTimeDays = null,
    string? EvaluationNotes = null);

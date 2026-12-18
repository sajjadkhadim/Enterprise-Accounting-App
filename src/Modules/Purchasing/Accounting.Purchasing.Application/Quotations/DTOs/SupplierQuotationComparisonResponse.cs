
namespace Accounting.Purchasing.Application.Quotations.DTOs;

public sealed record SupplierQuotationComparisonResponse(
    Guid Id,
    Guid CompanyId,
    Guid RequestForQuotationId,
    string ComparisonNumber,
    DateTime ComparisonDateUtc,
    string Status,
    Guid? SelectedQuotationId,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc,
    string? Notes,
    IReadOnlyList<SupplierQuotationComparisonLineResponse> Lines);

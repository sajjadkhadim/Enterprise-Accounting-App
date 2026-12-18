namespace Accounting.Purchasing.Application.Rfqs.DTOs;

public sealed record CreateRequestForQuotationLineRequest(
    string ItemDescription,
    decimal RequestedQuantity,
    string UnitOfMeasure,
    string? ItemCode = null,
    DateTime? RequiredDateUtc = null,
    string? Specifications = null);
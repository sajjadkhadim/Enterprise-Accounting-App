
namespace Accounting.Purchasing.Application.Requisitions.DTOs;

public sealed record PurchaseRequisitionLineResponse(
    Guid Id,
    int LineNumber,
    string ItemDescription,
    string? ItemCode,
    decimal RequestedQuantity,
    string UnitOfMeasure,
    decimal? EstimatedUnitPrice,
    string? CurrencyCode,
    DateTime? RequiredDateUtc,
    string? Notes);

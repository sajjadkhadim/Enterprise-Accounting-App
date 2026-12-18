
namespace Accounting.Purchasing.Application.Requisitions.DTOs;

public sealed record CreatePurchaseRequisitionLineRequest(
    string ItemDescription,
    decimal RequestedQuantity,
    string UnitOfMeasure,
    decimal? EstimatedUnitPrice = null,
    string? CurrencyCode = null,
    DateTime? RequiredDateUtc = null,
    string? ItemCode = null,
    string? Notes = null);

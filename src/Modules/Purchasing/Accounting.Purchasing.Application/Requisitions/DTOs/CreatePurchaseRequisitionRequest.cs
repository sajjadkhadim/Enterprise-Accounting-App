
namespace Accounting.Purchasing.Application.Requisitions.DTOs;

public sealed record CreatePurchaseRequisitionRequest(
    string RequisitionNumber,
    DateTime RequisitionDateUtc,
    string? Description,
    IReadOnlyCollection<CreatePurchaseRequisitionLineRequest> Lines);

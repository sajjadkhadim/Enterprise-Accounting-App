
using Accounting.Purchasing.Domain.Requisitions.Enums;

namespace Accounting.Purchasing.Application.Requisitions.DTOs;

public sealed record PurchaseRequisitionResponse(
    Guid Id,
    Guid CompanyId,
    string RequisitionNumber,
    DateTime RequisitionDateUtc,
    Guid RequestedByUserId,
    string? Description,
    PurchaseRequisitionStatus Status,
    DateTime? SubmittedAtUtc,
    DateTime? ApprovedAtUtc,
    Guid? ApprovedByUserId,
    Guid? ApprovalWorkflowId,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<PurchaseRequisitionLineResponse> Lines);

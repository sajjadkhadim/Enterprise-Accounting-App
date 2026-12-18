
using Accounting.Purchasing.Domain.Approvals.Enums;

namespace Accounting.Purchasing.Application.Approvals.DTOs;

public sealed record ApprovalWorkflowResponse(
    Guid Id,
    Guid CompanyId,
    string DocumentType,
    Guid DocumentId,
    string DocumentNumber,
    decimal DocumentAmount,
    string CurrencyCode,
    ApprovalWorkflowStatus Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc,
    IReadOnlyCollection<ApprovalStepResponse> Steps);

public sealed record ApprovalStepResponse(
    Guid Id,
    int StepNumber,
    Guid AssignedApproverUserId,
    ApprovalStatus Status,
    Guid? ActionedByUserId,
    DateTime? ActionedAtUtc,
    string? Comments);

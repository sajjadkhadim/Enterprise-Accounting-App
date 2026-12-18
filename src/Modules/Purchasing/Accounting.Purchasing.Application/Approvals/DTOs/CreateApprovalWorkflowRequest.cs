
namespace Accounting.Purchasing.Application.Approvals.DTOs;

public sealed record CreateApprovalWorkflowRequest(
    string DocumentType,
    Guid DocumentId,
    string DocumentNumber,
    decimal DocumentAmount,
    string CurrencyCode,
    IReadOnlyCollection<CreateApprovalStepRequest> Steps);

public sealed record CreateApprovalStepRequest(
    int StepNumber,
    Guid AssignedApproverUserId);


namespace Accounting.Purchasing.Application.Approvals.DTOs;

public sealed record SaveApprovalPolicyRequest(
    string PolicyName,
    string DocumentType,
    IReadOnlyCollection<SaveApprovalPolicyStepRequest> Steps);

public sealed record SaveApprovalPolicyStepRequest(
    int StepNumber,
    Guid AssignedApproverUserId);

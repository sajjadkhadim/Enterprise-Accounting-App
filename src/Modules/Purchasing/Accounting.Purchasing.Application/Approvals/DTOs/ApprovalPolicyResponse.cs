
namespace Accounting.Purchasing.Application.Approvals.DTOs;

public sealed class ApprovalPolicyResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string PolicyName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public IReadOnlyList<ApprovalPolicyStepResponse> Steps { get; set; }
        = Array.Empty<ApprovalPolicyStepResponse>();
}

public sealed class ApprovalPolicyStepResponse
{
    public Guid Id { get; set; }
    public int StepNumber { get; set; }
    public Guid AssignedApproverUserId { get; set; }
}

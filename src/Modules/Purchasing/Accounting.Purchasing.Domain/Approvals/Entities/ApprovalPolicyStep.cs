
namespace Accounting.Purchasing.Domain.Approvals.Entities;

public sealed class ApprovalPolicyStep
{
    public Guid Id { get; private set; }

    public int StepNumber { get; private set; }

    public Guid AssignedApproverUserId { get; private set; }

    private ApprovalPolicyStep() { }

    public ApprovalPolicyStep(
        int stepNumber,
        Guid assignedApproverUserId)
    {
        if (stepNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(stepNumber));

        if (assignedApproverUserId == Guid.Empty)
            throw new ArgumentException(
                "Assigned approver user ID is required.");

        Id = Guid.NewGuid();
        StepNumber = stepNumber;
        AssignedApproverUserId = assignedApproverUserId;
    }

    public void UpdateApprover(Guid assignedApproverUserId)
    {
        if (assignedApproverUserId == Guid.Empty)
            throw new ArgumentException(
                "Assigned approver user ID is required.");

        AssignedApproverUserId = assignedApproverUserId;
    }
}

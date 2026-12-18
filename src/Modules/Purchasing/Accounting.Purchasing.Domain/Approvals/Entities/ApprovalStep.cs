
using Accounting.Purchasing.Domain.Approvals.Enums;

namespace Accounting.Purchasing.Domain.Approvals.Entities;

public sealed class ApprovalStep
{
    public Guid Id { get; private set; }

    public int StepNumber { get; private set; }

    public Guid AssignedApproverUserId { get; private set; }

    public ApprovalStatus Status { get; private set; }
        = ApprovalStatus.Pending;

    public Guid? ActionedByUserId { get; private set; }

    public DateTime? ActionedAtUtc { get; private set; }

    public string? Comments { get; private set; }

    private ApprovalStep() { }

    public ApprovalStep(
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

    public void Approve(Guid userId, string? comments = null)
    {
        ValidateAction(userId);

        Status = ApprovalStatus.Approved;
        RecordAction(userId, comments);
    }

    public void Reject(Guid userId, string? comments = null)
    {
        ValidateAction(userId);

        Status = ApprovalStatus.Rejected;
        RecordAction(userId, comments);
    }

    public void Skip(Guid userId, string? comments = null)
    {
        ValidateAction(userId);

        Status = ApprovalStatus.Skipped;
        RecordAction(userId, comments);
    }

    private void ValidateAction(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (Status != ApprovalStatus.Pending)
            throw new InvalidOperationException(
                "Only pending approval steps can be actioned.");

        if (userId != AssignedApproverUserId)
            throw new InvalidOperationException(
                "Only the assigned approver can action this step.");
    }

    private void RecordAction(Guid userId, string? comments)
    {
        ActionedByUserId = userId;
        ActionedAtUtc = DateTime.UtcNow;
        Comments = string.IsNullOrWhiteSpace(comments)
            ? null
            : comments.Trim();
    }
}

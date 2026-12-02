using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class BankStatementReview
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid BankStatementId { get; private set; }

    public Guid AssignedReviewerUserId { get; private set; }
    public Guid AssignedByUserId { get; private set; }
    public DateTime AssignedAtUtc { get; private set; }

    public BankStatementReviewStatus Status { get; private set; }

    public Guid? SubmittedByUserId { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }
    public DateTime? ReviewedAtUtc { get; private set; }

    public string? RejectionReason { get; private set; }

    private BankStatementReview()
    {
    }

    public BankStatementReview(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankStatementId,
        Guid assignedReviewerUserId,
        Guid assignedByUserId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankStatementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        if (assignedReviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (assignedByUserId == Guid.Empty)
            throw new ArgumentException("Assigning user ID is required.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankStatementId = bankStatementId;
        AssignedReviewerUserId = assignedReviewerUserId;
        AssignedByUserId = assignedByUserId;
        AssignedAtUtc = DateTime.UtcNow;
        Status = BankStatementReviewStatus.NotSubmitted;
    }

    public void AssignReviewer(
        Guid reviewerUserId,
        Guid assignedByUserId)
    {
        if (reviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (assignedByUserId == Guid.Empty)
            throw new ArgumentException("Assigning user ID is required.");

        if (Status == BankStatementReviewStatus.PendingApproval ||
            Status == BankStatementReviewStatus.Approved)
        {
            throw new InvalidOperationException(
                "Reviewer cannot be changed while approval is pending or completed.");
        }

        AssignedReviewerUserId = reviewerUserId;
        AssignedByUserId = assignedByUserId;
        AssignedAtUtc = DateTime.UtcNow;
    }

    public void Submit(Guid submittedByUserId)
    {
        if (submittedByUserId == Guid.Empty)
            throw new ArgumentException("Submitting user ID is required.");

        if (Status != BankStatementReviewStatus.NotSubmitted &&
            Status != BankStatementReviewStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Only unsubmitted or rejected reviews can be submitted.");
        }

        SubmittedByUserId = submittedByUserId;
        SubmittedAtUtc = DateTime.UtcNow;
        ReviewedByUserId = null;
        ReviewedAtUtc = null;
        RejectionReason = null;
        Status = BankStatementReviewStatus.PendingApproval;
    }

    public void Approve(Guid reviewerUserId)
    {
        if (reviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (Status != BankStatementReviewStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending reviews can be approved.");

        if (reviewerUserId != AssignedReviewerUserId)
            throw new InvalidOperationException(
                "Only the assigned reviewer can approve this statement.");

        if (reviewerUserId == SubmittedByUserId)
            throw new InvalidOperationException(
                "The user who submitted the reconciliation cannot approve it.");

        ReviewedByUserId = reviewerUserId;
        ReviewedAtUtc = DateTime.UtcNow;
        Status = BankStatementReviewStatus.Approved;
    }

    public void Reject(
        Guid reviewerUserId,
        string reason)
    {
        if (reviewerUserId == Guid.Empty)
            throw new ArgumentException("Reviewer user ID is required.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.");

        if (reason.Trim().Length > 500)
            throw new ArgumentException(
                "Rejection reason cannot exceed 500 characters.");

        if (Status != BankStatementReviewStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending reviews can be rejected.");

        if (reviewerUserId != AssignedReviewerUserId)
            throw new InvalidOperationException(
                "Only the assigned reviewer can reject this statement.");

        if (reviewerUserId == SubmittedByUserId)
            throw new InvalidOperationException(
                "The user who submitted the reconciliation cannot reject it.");

        ReviewedByUserId = reviewerUserId;
        ReviewedAtUtc = DateTime.UtcNow;
        RejectionReason = reason.Trim();
        Status = BankStatementReviewStatus.Rejected;
    }
}
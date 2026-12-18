
using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Approvals.Enums;

namespace Accounting.Purchasing.Domain.Approvals.Entities;

public sealed class ApprovalWorkflow : TenantEntity
{
    private readonly List<ApprovalStep> _steps = [];

    public Guid CompanyId { get; private set; }
    public string DocumentType { get; private set; } = string.Empty;
    public Guid DocumentId { get; private set; }
    public string DocumentNumber { get; private set; } = string.Empty;
    public decimal DocumentAmount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public ApprovalWorkflowStatus Status { get; private set; }
        = ApprovalWorkflowStatus.Pending;

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public IReadOnlyCollection<ApprovalStep> Steps =>
        _steps.AsReadOnly();

    private ApprovalWorkflow() { }

    public ApprovalWorkflow(
        Guid tenantId,
        Guid companyId,
        string documentType,
        Guid documentId,
        string documentNumber,
        decimal documentAmount,
        string currencyCode)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(documentType))
            throw new ArgumentException("Document type is required.");

        if (documentId == Guid.Empty)
            throw new ArgumentException("Document ID is required.");

        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentException("Document number is required.");

        if (documentAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(documentAmount));

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid 3-character currency code is required.");

        CompanyId = companyId;
        DocumentType = documentType.Trim();
        DocumentId = documentId;
        DocumentNumber = documentNumber.Trim();
        DocumentAmount = documentAmount;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddStep(ApprovalStep step)
    {
        if (Status != ApprovalWorkflowStatus.Pending)
            throw new InvalidOperationException(
                "Steps can only be added to pending workflows.");

        ArgumentNullException.ThrowIfNull(step);

        if (_steps.Any(x => x.StepNumber == step.StepNumber))
            throw new InvalidOperationException(
                "Approval step number already exists.");

        _steps.Add(step);
        _steps.Sort((a, b) => a.StepNumber.CompareTo(b.StepNumber));
    }

    public void Start()
    {
        if (Status != ApprovalWorkflowStatus.Pending)
            throw new InvalidOperationException(
                "Only pending workflows can be started.");

        if (_steps.Count == 0)
            throw new InvalidOperationException(
                "An approval workflow must contain at least one step.");

        Status = ApprovalWorkflowStatus.InProgress;
    }

    public void Complete()
    {
        if (Status != ApprovalWorkflowStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress workflows can be completed.");

        if (_steps.Any(x => x.Status != ApprovalStatus.Approved &&
                            x.Status != ApprovalStatus.Skipped))
            throw new InvalidOperationException(
                "All approval steps must be approved or skipped.");

        Status = ApprovalWorkflowStatus.Approved;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != ApprovalWorkflowStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress workflows can be rejected.");

        Status = ApprovalWorkflowStatus.Rejected;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == ApprovalWorkflowStatus.Approved ||
            Status == ApprovalWorkflowStatus.Rejected ||
            Status == ApprovalWorkflowStatus.Cancelled)
            throw new InvalidOperationException(
                "This workflow cannot be cancelled.");

        Status = ApprovalWorkflowStatus.Cancelled;
        CompletedAtUtc = DateTime.UtcNow;
    }
}

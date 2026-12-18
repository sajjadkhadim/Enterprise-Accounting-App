
using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Requisitions.Enums;

namespace Accounting.Purchasing.Domain.Requisitions.Entities;

public sealed class PurchaseRequisition : TenantEntity
{
    private readonly List<PurchaseRequisitionLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public string RequisitionNumber { get; private set; } = string.Empty;
    public DateTime RequisitionDateUtc { get; private set; }
    public Guid RequestedByUserId { get; private set; }
    public string? Description { get; private set; }
    public PurchaseRequisitionStatus Status { get; private set; } = PurchaseRequisitionStatus.Draft;
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public Guid? ApprovalWorkflowId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<PurchaseRequisitionLine> Lines => _lines.AsReadOnly();

    private PurchaseRequisition() { }

    public PurchaseRequisition(
        Guid tenantId,
        Guid companyId,
        string requisitionNumber,
        DateTime requisitionDateUtc,
        Guid requestedByUserId,
        string? description = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(requisitionNumber))
            throw new ArgumentException("Requisition number is required.");

        if (requestedByUserId == Guid.Empty)
            throw new ArgumentException("Requested by user ID is required.");

        CompanyId = companyId;
        RequisitionNumber = requisitionNumber.Trim();
        RequisitionDateUtc = requisitionDateUtc;
        RequestedByUserId = requestedByUserId;
        Description = Normalize(description);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(PurchaseRequisitionLine line)
    {
        if (Status != PurchaseRequisitionStatus.Draft)
            throw new InvalidOperationException(
                "Lines can only be added to draft requisitions.");

        ArgumentNullException.ThrowIfNull(line);

        if (line.CompanyId != CompanyId)
            throw new InvalidOperationException(
                "Requisition line company must match the header.");

        if (_lines.Any(x => x.LineNumber == line.LineNumber))
            throw new InvalidOperationException(
                "Requisition line number already exists.");

        _lines.Add(line);
    }

    public void Submit()
    {
        if (Status != PurchaseRequisitionStatus.Draft)
            throw new InvalidOperationException(
                "Only draft requisitions can be submitted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A requisition must contain at least one line.");

        Status = PurchaseRequisitionStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
    }

    public void Approve(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Approver user ID is required.");

        if (Status != PurchaseRequisitionStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted requisitions can be approved.");

        Status = PurchaseRequisitionStatus.Approved;
        ApprovedAtUtc = DateTime.UtcNow;
        ApprovedByUserId = userId;
    }

    public void Reject()
    {
        if (Status != PurchaseRequisitionStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted requisitions can be rejected.");

        Status = PurchaseRequisitionStatus.Rejected;
    }

    public void Cancel()
    {
        if (Status == PurchaseRequisitionStatus.Approved ||
            Status == PurchaseRequisitionStatus.Rejected ||
            Status == PurchaseRequisitionStatus.Cancelled)
            throw new InvalidOperationException(
                "This requisition cannot be cancelled.");

        Status = PurchaseRequisitionStatus.Cancelled;
    }

    public void LinkApprovalWorkflow(Guid approvalWorkflowId)
    {
        if (approvalWorkflowId == Guid.Empty)
            throw new ArgumentException("Approval workflow ID is required.");

        if (Status != PurchaseRequisitionStatus.Submitted)
            throw new InvalidOperationException(
                "An approval workflow can only be linked to a submitted requisition.");

        if (ApprovalWorkflowId.HasValue)
            throw new InvalidOperationException(
                "An approval workflow is already linked to this requisition.");

        ApprovalWorkflowId = approvalWorkflowId;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

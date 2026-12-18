
using Accounting.Domain.Common.Entities;

namespace Accounting.Purchasing.Domain.Approvals.Entities;

public sealed class ApprovalPolicy : TenantEntity
{
    private readonly List<ApprovalPolicyStep> _steps = [];

    public Guid CompanyId { get; private set; }

    public string PolicyName { get; private set; } = string.Empty;

    public string DocumentType { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<ApprovalPolicyStep> Steps =>
        _steps.AsReadOnly();

    private ApprovalPolicy() { }

    public ApprovalPolicy(
        Guid tenantId,
        Guid companyId,
        string policyName,
        string documentType)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(policyName))
            throw new ArgumentException("Policy name is required.");

        if (string.IsNullOrWhiteSpace(documentType))
            throw new ArgumentException("Document type is required.");

        CompanyId = companyId;
        PolicyName = policyName.Trim();
        DocumentType = documentType.Trim();
        IsActive = false;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddStep(ApprovalPolicyStep step)
    {
        if (IsActive)
            throw new InvalidOperationException(
                "Deactivate the policy before modifying its steps.");

        ArgumentNullException.ThrowIfNull(step);

        if (_steps.Any(x => x.StepNumber == step.StepNumber))
            throw new InvalidOperationException(
                "Approval step number already exists.");

        _steps.Add(step);
        _steps.Sort((a, b) => a.StepNumber.CompareTo(b.StepNumber));

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RemoveStep(int stepNumber)
    {
        if (IsActive)
            throw new InvalidOperationException(
                "Deactivate the policy before modifying its steps.");

        var step = _steps.FirstOrDefault(
            x => x.StepNumber == stepNumber);

        if (step is null)
            throw new KeyNotFoundException("Approval policy step not found.");

        _steps.Remove(step);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (_steps.Count == 0)
            throw new InvalidOperationException(
                "An approval policy must contain at least one step.");

        for (var i = 0; i < _steps.Count; i++)
        {
            if (_steps[i].StepNumber != i + 1)
                throw new InvalidOperationException(
                    "Approval policy steps must be consecutive, starting at 1.");
        }

        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}

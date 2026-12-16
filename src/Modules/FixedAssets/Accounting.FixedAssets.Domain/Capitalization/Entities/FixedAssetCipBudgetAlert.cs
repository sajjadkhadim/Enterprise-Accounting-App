using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipBudgetAlert : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid CipProjectId { get; private set; }

    public string AlertType { get; private set; } = string.Empty;
    public decimal ApprovedBudget { get; private set; }
    public decimal AccumulatedCost { get; private set; }
    public decimal UtilizationPercentage { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public bool IsAcknowledged { get; private set; }
    public Guid? AcknowledgedByUserId { get; private set; }
    public DateTime? AcknowledgedAtUtc { get; private set; }
    public string Severity { get; private set; } = "Warning";

    public int EscalationLevel { get; private set; }

    public DateTime? LastEscalatedAtUtc { get; private set; }

    public bool IsResolved { get; private set; }

    public Guid? ResolvedByUserId { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }
    private FixedAssetCipBudgetAlert()
    {
    }

    public FixedAssetCipBudgetAlert(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        string alertType,
        decimal approvedBudget,
        decimal accumulatedCost,
        decimal utilizationPercentage)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        if (string.IsNullOrWhiteSpace(alertType))
            throw new ArgumentException("Alert type is required.");

        if (approvedBudget <= 0)
            throw new ArgumentException("Approved budget must be positive.");

        if (accumulatedCost < 0)
            throw new ArgumentException("Accumulated cost cannot be negative.");

        if (utilizationPercentage < 0)
            throw new ArgumentException("Utilization cannot be negative.");

        CompanyId = companyId;
        CipProjectId = cipProjectId;
        AlertType = alertType.Trim();
        ApprovedBudget = approvedBudget;
        AccumulatedCost = accumulatedCost;
        UtilizationPercentage = utilizationPercentage;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Acknowledge(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Acknowledging user ID is required.");

        if (IsAcknowledged)
            throw new InvalidOperationException(
                "This budget alert has already been acknowledged.");

        IsAcknowledged = true;
        AcknowledgedByUserId = userId;
        AcknowledgedAtUtc = DateTime.UtcNow;
    }

    public void Escalate()
    {
        if (IsAcknowledged || IsResolved)
            throw new InvalidOperationException(
                "Acknowledged or resolved alerts cannot be escalated.");

        EscalationLevel++;

        Severity = EscalationLevel switch
        {
            1 => "Critical",
            2 => "Urgent",
            _ => "Emergency"
        };

        LastEscalatedAtUtc = DateTime.UtcNow;
    }

    public void Resolve(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Resolving user ID is required.");

        if (IsResolved)
            throw new InvalidOperationException(
                "This budget alert has already been resolved.");

        if (!IsAcknowledged)
            throw new InvalidOperationException(
                "An alert must be acknowledged before it can be resolved.");

        IsResolved = true;
        ResolvedByUserId = userId;
        ResolvedAtUtc = DateTime.UtcNow;
    }
}
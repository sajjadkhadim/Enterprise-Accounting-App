
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipProject : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public string ProjectCode { get; private set; } = string.Empty;
    public string ProjectName { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public DateTime StartDateUtc { get; private set; }
    public DateTime? ExpectedCompletionDateUtc { get; private set; }
    public DateTime? ActualCompletionDateUtc { get; private set; }

    public decimal TotalAccumulatedCost { get; private set; }
    public decimal? ApprovedBudget { get; private set; }
    public decimal BudgetUtilizationPercentage =>
        ApprovedBudget.HasValue && ApprovedBudget.Value > 0
            ? Math.Round(
                TotalAccumulatedCost / ApprovedBudget.Value * 100m,
                2)
            : 0m;
    public decimal BudgetVariance =>
        ApprovedBudget.HasValue
            ? ApprovedBudget.Value - TotalAccumulatedCost
            : 0m;

    public DateTime? BudgetApprovedAtUtc { get; private set; }

    public Guid? BudgetApprovedByUserId { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";

    public string Status { get; private set; } = "Open";

    private FixedAssetCipProject()
    {
    }

    public FixedAssetCipProject(
        Guid tenantId,
        Guid companyId,
        string projectCode,
        string projectName,
        string currencyCode,
        DateTime startDateUtc,
        DateTime? expectedCompletionDateUtc = null,
        string? description = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(projectCode))
            throw new ArgumentException("Project code is required.");

        if (string.IsNullOrWhiteSpace(projectName))
            throw new ArgumentException("Project name is required.");

        if (expectedCompletionDateUtc.HasValue &&
            expectedCompletionDateUtc.Value < startDateUtc)
            throw new ArgumentException(
                "Expected completion date cannot precede the start date.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A valid three-character currency code is required.");
        }
        CompanyId = companyId;
        ProjectCode = projectCode.Trim();
        ProjectName = projectName.Trim();
        StartDateUtc = startDateUtc;
        ExpectedCompletionDateUtc = expectedCompletionDateUtc;
        Description = description?.Trim();
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
    }

    public void SetApprovedBudget(
    decimal approvedBudget,
    Guid approvedByUserId)
    {
        if (Status != "Open")
            throw new InvalidOperationException(
                "Budget can only be set for open CIP projects.");

        if (approvedBudget <= 0)
            throw new ArgumentException(
                "Approved budget must be greater than zero.");

        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Budget approver user ID is required.");

        ApprovedBudget = approvedBudget;
        BudgetApprovedByUserId = approvedByUserId;
        BudgetApprovedAtUtc = DateTime.UtcNow;
    }

    public void AddAccumulatedCost(decimal amount)
    {
        if (Status != "Open")
            throw new InvalidOperationException(
                "Costs can only be added to open CIP projects.");

        if (amount <= 0)
            throw new ArgumentException(
                "Accumulated cost must be greater than zero.");

        TotalAccumulatedCost += amount;
    }

    public void Complete(DateTime actualCompletionDateUtc)
    {
        if (Status != "Open")
            throw new InvalidOperationException(
                "Only open CIP projects can be completed.");

        if (actualCompletionDateUtc < StartDateUtc)
            throw new ArgumentException(
                "Completion date cannot precede the start date.");

        ActualCompletionDateUtc = actualCompletionDateUtc;
        Status = "Completed";
    }

    public void MarkCapitalized()
    {
        if (Status != "Completed")
            throw new InvalidOperationException(
                "Only completed CIP projects can be capitalized.");

        if (TotalAccumulatedCost <= 0)
            throw new InvalidOperationException(
                "A CIP project with no accumulated costs cannot be capitalized.");

        Status = "Capitalized";
    }

    public void Cancel()
    {
        if (Status == "Capitalized")
            throw new InvalidOperationException(
                "A capitalized CIP project cannot be cancelled.");

        if (Status == "Cancelled")
            throw new InvalidOperationException(
                "The CIP project is already cancelled.");

        Status = "Cancelled";
    }
}

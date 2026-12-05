
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Budgets.Entities;

public sealed class FixedAssetBudgetLine : TenantEntity
{
    public Guid BudgetId { get; private set; }
    public Guid CategoryId { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public DateOnly ExpectedAcquisitionDate { get; private set; }

    public int PlannedQuantity { get; private set; }

    public decimal UnitBudgetAmount { get; private set; }

    public decimal TotalBudgetAmount { get; private set; }

    private FixedAssetBudgetLine() { }

    public FixedAssetBudgetLine(
        Guid tenantId,
        Guid budgetId,
        Guid categoryId,
        string description,
        DateOnly expectedAcquisitionDate,
        int plannedQuantity,
        decimal unitBudgetAmount)
        : base(tenantId)
    {
        if (budgetId == Guid.Empty)
            throw new ArgumentException("Budget ID is required.");

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Asset category ID is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        description = description.Trim();

        if (description.Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.");

        if (plannedQuantity <= 0)
            throw new ArgumentException(
                "Planned quantity must be greater than zero.");

        if (unitBudgetAmount <= 0)
            throw new ArgumentException(
                "Unit budget amount must be greater than zero.");

        BudgetId = budgetId;
        CategoryId = categoryId;
        Description = description;
        ExpectedAcquisitionDate = expectedAcquisitionDate;
        PlannedQuantity = plannedQuantity;

        UnitBudgetAmount = decimal.Round(
            unitBudgetAmount, 2, MidpointRounding.AwayFromZero);

        TotalBudgetAmount = decimal.Round(
            UnitBudgetAmount * plannedQuantity,
            2,
            MidpointRounding.AwayFromZero);
    }

    public void Update(
        Guid categoryId,
        string description,
        DateOnly expectedAcquisitionDate,
        int plannedQuantity,
        decimal unitBudgetAmount)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("Asset category ID is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        description = description.Trim();

        if (description.Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.");

        if (plannedQuantity <= 0)
            throw new ArgumentException(
                "Planned quantity must be greater than zero.");

        if (unitBudgetAmount <= 0)
            throw new ArgumentException(
                "Unit budget amount must be greater than zero.");

        CategoryId = categoryId;
        Description = description;
        ExpectedAcquisitionDate = expectedAcquisitionDate;
        PlannedQuantity = plannedQuantity;

        UnitBudgetAmount = decimal.Round(
            unitBudgetAmount, 2, MidpointRounding.AwayFromZero);

        TotalBudgetAmount = decimal.Round(
            UnitBudgetAmount * plannedQuantity,
            2,
            MidpointRounding.AwayFromZero);
    }
}

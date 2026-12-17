
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Valuation.Entities;

public sealed class InventoryCostingPolicy : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public string CostingMethod { get; private set; } = "WeightedAverage";

    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private InventoryCostingPolicy() { }

    public InventoryCostingPolicy(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string costingMethod)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        ValidateCostingMethod(costingMethod);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        CostingMethod = costingMethod.Trim();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void UpdateCostingMethod(string costingMethod)
    {
        ValidateCostingMethod(costingMethod);

        CostingMethod = costingMethod.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ValidateCostingMethod(string costingMethod)
    {
        if (costingMethod is not "FIFO"
            and not "WeightedAverage"
            and not "StandardCost")
        {
            throw new ArgumentException(
                "Costing method must be FIFO, WeightedAverage, or StandardCost.");
        }
    }
}

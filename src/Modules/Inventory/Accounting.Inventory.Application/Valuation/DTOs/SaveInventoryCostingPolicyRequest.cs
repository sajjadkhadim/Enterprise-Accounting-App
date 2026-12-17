
namespace Accounting.Inventory.Application.Valuation.DTOs;

public sealed class SaveInventoryCostingPolicyRequest
{
    public Guid AccountingBookId { get; set; }

    public string CostingMethod { get; set; } = "WeightedAverage";
}

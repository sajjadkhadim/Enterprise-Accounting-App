
namespace Accounting.Inventory.Application.Valuation.DTOs;

public sealed class InventoryCostingPolicyResponse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid AccountingBookId { get; set; }

    public string CostingMethod { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}

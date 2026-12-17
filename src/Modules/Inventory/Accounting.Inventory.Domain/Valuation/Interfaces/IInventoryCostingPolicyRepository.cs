
using Accounting.Inventory.Domain.Valuation.Entities;

namespace Accounting.Inventory.Domain.Valuation.Interfaces;

public interface IInventoryCostingPolicyRepository
{
    Task<InventoryCostingPolicy?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryCostingPolicy policy,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

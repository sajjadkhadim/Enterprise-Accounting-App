
using Accounting.Inventory.Application.Valuation.DTOs;

namespace Accounting.Inventory.Application.Valuation.Interfaces;

public interface IInventoryCostingPolicyService
{
    Task<InventoryCostingPolicyResponse> SaveAsync(
        Guid tenantId,
        Guid companyId,
        SaveInventoryCostingPolicyRequest request,
        CancellationToken cancellationToken = default);

    Task<InventoryCostingPolicyResponse?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);
}

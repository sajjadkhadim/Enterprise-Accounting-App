
using Accounting.Inventory.Domain.Valuation.Entities;

namespace Accounting.Inventory.Domain.Valuation.Interfaces;

public interface IInventoryValuationRepository
{
    Task<InventoryValuation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid valuationId,
        CancellationToken cancellationToken = default);

    Task<InventoryValuation?> GetByItemAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId,
        string costingMethod,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryValuation>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryValuation valuation,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

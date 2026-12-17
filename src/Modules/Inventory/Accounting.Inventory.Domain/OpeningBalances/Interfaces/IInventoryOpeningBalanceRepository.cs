
using Accounting.Inventory.Domain.OpeningBalances.Entities;

namespace Accounting.Inventory.Domain.OpeningBalances.Interfaces;

public interface IInventoryOpeningBalanceRepository
{
    Task<InventoryOpeningBalance?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid openingBalanceId,
        CancellationToken cancellationToken = default);

    Task<InventoryOpeningBalance?> GetByReferenceAsync(
        Guid tenantId,
        Guid companyId,
        string referenceNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryOpeningBalance>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryOpeningBalance openingBalance,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

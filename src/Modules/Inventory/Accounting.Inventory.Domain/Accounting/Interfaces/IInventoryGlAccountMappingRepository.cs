using Accounting.Inventory.Domain.Accounting.Entities;

namespace Accounting.Inventory.Domain.Accounting.Interfaces;

public interface IInventoryGlAccountMappingRepository
{
    Task<InventoryGlAccountMapping?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        InventoryGlAccountMapping mapping,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
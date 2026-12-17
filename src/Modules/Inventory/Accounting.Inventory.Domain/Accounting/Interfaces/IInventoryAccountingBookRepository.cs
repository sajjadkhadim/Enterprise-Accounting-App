namespace Accounting.Inventory.Domain.Accounting.Interfaces;

public interface IInventoryAccountingBookRepository
{
    Task<bool> IsActiveForCompanyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorInvoiceEmailHistoryRepository
{
    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoiceEmailHistory>> GetByInvoiceAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceVendorInvoiceEmailHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
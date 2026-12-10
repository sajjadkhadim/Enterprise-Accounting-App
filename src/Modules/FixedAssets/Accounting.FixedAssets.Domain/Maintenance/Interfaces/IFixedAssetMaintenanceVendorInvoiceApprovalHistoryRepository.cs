using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository
{
    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoiceApprovalHistory>>
        GetByInvoiceAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid invoiceId,
            CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceVendorInvoiceApprovalHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
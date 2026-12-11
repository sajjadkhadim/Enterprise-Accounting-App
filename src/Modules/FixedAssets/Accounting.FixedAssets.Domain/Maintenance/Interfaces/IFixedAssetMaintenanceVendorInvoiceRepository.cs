using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorInvoiceRepository
{
    Task<FixedAssetMaintenanceVendorInvoice?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetByVendorAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid vendorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetByWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetFilteredAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        MaintenanceVendorInvoiceApprovalStatus? approvalStatus,
        Guid? vendorId,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetOutstandingAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetMaintenanceVendorInvoice?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByInvoiceNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string invoiceNumber,
        Guid? excludeInvoiceId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceVendorInvoice invoice,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
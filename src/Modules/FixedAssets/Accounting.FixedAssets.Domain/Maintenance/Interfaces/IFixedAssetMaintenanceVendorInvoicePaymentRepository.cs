using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceVendorInvoicePaymentRepository
{
    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoicePayment>> GetByInvoiceAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoicePayment>> GetByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default);
        
    Task<bool> PaymentReferenceExistsAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string paymentReference,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceVendorInvoicePayment payment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
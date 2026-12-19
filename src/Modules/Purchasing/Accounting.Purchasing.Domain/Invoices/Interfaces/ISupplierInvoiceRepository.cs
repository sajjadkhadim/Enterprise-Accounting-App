
using Accounting.Purchasing.Domain.Invoices.Entities;

namespace Accounting.Purchasing.Domain.Invoices.Interfaces;

public interface ISupplierInvoiceRepository
{
    Task<SupplierInvoice?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<SupplierInvoice?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierInvoice>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId = null,
        string? invoiceNumber = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        string invoiceNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierInvoice>> GetByPurchaseOrderIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierInvoice invoice,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

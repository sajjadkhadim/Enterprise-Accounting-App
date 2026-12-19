
using Accounting.Purchasing.Domain.Invoices.Entities;

namespace Accounting.Purchasing.Domain.Invoices.Interfaces;

public interface ISupplierInvoiceMatchingAuditRepository
{
    Task<SupplierInvoiceMatchingAudit?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid auditId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierInvoiceMatchingAudit>> GetByInvoiceIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierInvoiceMatchingAudit audit,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

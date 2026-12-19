namespace Accounting.Purchasing.Application.Invoices.Interfaces;

public interface IPostSupplierInvoiceService
{
    Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid accountingBookId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
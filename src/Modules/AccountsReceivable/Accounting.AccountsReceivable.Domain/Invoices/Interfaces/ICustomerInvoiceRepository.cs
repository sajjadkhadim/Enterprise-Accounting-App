
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;

namespace Accounting.AccountsReceivable.Domain.Invoices.Interfaces;

public interface ICustomerInvoiceRepository
{
    Task<CustomerInvoice?> GetByIdAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<CustomerInvoice?> GetForUpdateAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string invoiceNumber,
        CancellationToken cancellationToken = default);

    Task<bool> CustomerIsValidAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> AccountingBookIsValidAsync(
        Guid accountingBookId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> AccountsBelongToAccountingBookAsync(
        IEnumerable<Guid> accountIds,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<bool> AccountsAreValidAsync(
        IEnumerable<Guid> accountIds,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task<(List<CustomerInvoice> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? customerId,
        CustomerInvoiceStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        CustomerInvoice invoice,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;

namespace Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;

public interface ICustomerCreditNoteRepository
{
    Task<CustomerCreditNote?> GetByIdAsync(
        Guid id,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<CustomerCreditNote?> GetForUpdateAsync(
        Guid id,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string creditNoteNumber,
        CancellationToken cancellationToken = default);

    Task<bool> CustomerExistsAsync(
        Guid customerId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> AccountsAreValidAsync(
        IEnumerable<Guid> accountIds,
        Guid tenantId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<CustomerInvoice?> GetInvoiceForUpdateAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<decimal> GetInvoiceOutstandingBalanceAsync(
        Guid invoiceId,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        CustomerCreditNote creditNote,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
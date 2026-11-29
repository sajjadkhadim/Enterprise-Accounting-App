using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;

namespace Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;

public interface ICustomerCreditNoteApplicationRepository
{
    Task<bool> InvoiceIsValidForApplicationAsync(
        Guid invoiceId,
        Guid tenantId,
        Guid companyId,
        Guid customerId,
        Guid accountingBookId,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<decimal> GetCreditNoteUnappliedBalanceAsync(
        Guid creditNoteId,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        CustomerCreditNoteApplication application,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
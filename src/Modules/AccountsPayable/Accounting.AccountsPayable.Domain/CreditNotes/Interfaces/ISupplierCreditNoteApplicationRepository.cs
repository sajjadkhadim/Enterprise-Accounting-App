
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;

namespace Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;

public interface ISupplierCreditNoteApplicationRepository
{
    Task<decimal> GetTotalAppliedAmountAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<List<SupplierCreditNoteApplication>> GetByCreditNoteIdAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierCreditNoteApplication application,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

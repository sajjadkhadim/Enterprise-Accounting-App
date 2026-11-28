using Accounting.AccountsPayable.Domain.CreditNotes.Entities;

namespace Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;

public interface ISupplierCreditNoteRepository
{
    Task<SupplierCreditNote?> GetByIdAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<SupplierCreditNote?> GetForUpdateAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string creditNoteNumber,
        CancellationToken cancellationToken = default);

    Task<bool> SupplierExistsAsync(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SupplierCreditNote creditNote,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
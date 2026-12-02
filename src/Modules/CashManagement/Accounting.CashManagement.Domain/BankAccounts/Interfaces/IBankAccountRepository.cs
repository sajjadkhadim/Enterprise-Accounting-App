
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.BankAccounts.Enums;

namespace Accounting.CashManagement.Domain.BankAccounts.Interfaces;

public interface IBankAccountRepository
{
    Task<BankAccount?> GetByIdAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<BankAccount?> GetForUpdateAsync(
        Guid bankAccountId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string accountName,
        CancellationToken cancellationToken = default);

    Task<bool> GeneralLedgerAccountIsValidAsync(
        Guid tenantId,
        Guid accountingBookId,
        Guid generalLedgerAccountId,
        CancellationToken cancellationToken = default);

    Task<bool> AccountingBookIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankAccount>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string? searchTerm = null,
        CancellationToken cancellationToken = default,
        BankAccountStatus? status = null,
        string? currencyCode = null);

    Task AddAsync(
        BankAccount bankAccount,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

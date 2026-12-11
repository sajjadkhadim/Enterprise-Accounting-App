
using Accounting.CashManagement.Domain.Transactions.Entities;

namespace Accounting.CashManagement.Domain.Transactions.Interfaces;

public interface ICashTransactionRepository
{
    Task<CashTransaction?> GetByIdAsync(
        Guid transactionId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<CashTransaction?> GetForUpdateAsync(
        Guid transactionId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string transactionNumber,
        CancellationToken cancellationToken = default);

    Task<bool> BankAccountIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<bool> CounterAccountIsValidAsync(
        Guid tenantId,
        Guid accountingBookId,
        Guid counterAccountId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashTransaction>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasOutstandingTransactionsAsync(
        Guid tenantId,
        Guid companyId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task<CashTransaction?> GetBySourceReferenceAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string sourceReferenceType,
        Guid sourceReferenceId,
        CancellationToken cancellationToken = default);
        
    Task AddAsync(
        CashTransaction transaction,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

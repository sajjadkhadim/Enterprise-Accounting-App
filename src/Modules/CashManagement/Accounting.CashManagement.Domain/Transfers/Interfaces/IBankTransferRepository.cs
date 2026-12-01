
using Accounting.CashManagement.Domain.Transfers.Entities;

namespace Accounting.CashManagement.Domain.Transfers.Interfaces;

public interface IBankTransferRepository
{
    Task<BankTransfer?> GetByIdAsync(
        Guid transferId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<BankTransfer?> GetForUpdateAsync(
        Guid transferId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string transferNumber,
        CancellationToken cancellationToken = default);

    Task<bool> BankAccountsAreValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid sourceBankAccountId,
        Guid destinationBankAccountId,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankTransfer>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? sourceBankAccountId = null,
        Guid? destinationBankAccountId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasOutstandingTransfersAsync(
        Guid tenantId,
        Guid companyId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BankTransfer transfer,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

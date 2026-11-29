
using Accounting.AccountsReceivable.Domain.Settings.Entities;

namespace Accounting.AccountsReceivable.Domain.Settings.Interfaces;

public interface IAccountsReceivableSettingsRepository
{
    Task<AccountsReceivableSettings?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<bool> AccountsAreValidAsync(
        Guid tenantId,
        Guid accountingBookId,
        Guid receivableControlAccountId,
        Guid? outputVatAccountId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        AccountsReceivableSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

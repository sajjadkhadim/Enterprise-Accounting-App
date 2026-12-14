
using Accounting.FixedAssets.Domain.Impairment.Entities;

namespace Accounting.FixedAssets.Domain.Impairment.Interfaces;

public interface IFixedAssetImpairmentAccountsRepository
{
    Task<FixedAssetImpairmentAccounts?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetImpairmentAccounts accounts,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

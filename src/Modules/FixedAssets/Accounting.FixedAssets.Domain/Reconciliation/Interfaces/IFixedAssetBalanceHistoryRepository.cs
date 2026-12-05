
using Accounting.FixedAssets.Domain.Reconciliation.Entities;

namespace Accounting.FixedAssets.Domain.Reconciliation.Interfaces;

public interface IFixedAssetBalanceHistoryRepository
{
    Task AddAsync(
        FixedAssetBalanceHistory history,
        CancellationToken cancellationToken = default);

    Task<FixedAssetBalanceHistory?> GetLatestAsync(
        Guid tenantId,
        Guid fixedAssetId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetBalanceHistory>> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);
}


using Accounting.FixedAssets.Domain.Impairment.Entities;

namespace Accounting.FixedAssets.Domain.Impairment.Interfaces;

public interface IFixedAssetImpairmentHistoryRepository
{
    Task AddAsync(
        FixedAssetImpairmentHistory history,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetImpairmentHistory>> GetByImpairmentIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

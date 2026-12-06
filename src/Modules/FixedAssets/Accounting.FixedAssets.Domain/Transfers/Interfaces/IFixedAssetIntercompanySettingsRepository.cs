
using Accounting.FixedAssets.Domain.Transfers.Entities;

namespace Accounting.FixedAssets.Domain.Transfers.Interfaces;

public interface IFixedAssetIntercompanySettingsRepository
{
    Task<bool> AccountingBookBelongsToCompanyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetIntercompanySettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetIntercompanySettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

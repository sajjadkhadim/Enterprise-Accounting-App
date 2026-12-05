
using Accounting.FixedAssets.Domain.Disposal.Entities;

namespace Accounting.FixedAssets.Domain.Disposal.Interfaces;

public interface IFixedAssetDisposalSettingsRepository
{
    Task<FixedAssetDisposalSettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetDisposalSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetDisposalSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

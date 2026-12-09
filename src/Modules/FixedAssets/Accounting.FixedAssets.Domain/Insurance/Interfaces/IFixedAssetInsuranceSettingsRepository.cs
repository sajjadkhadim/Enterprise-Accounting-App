
using Accounting.FixedAssets.Domain.Insurance.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Interfaces;

public interface IFixedAssetInsuranceSettingsRepository
{
    Task<FixedAssetInsuranceSettings?> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetInsuranceSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetInsuranceSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

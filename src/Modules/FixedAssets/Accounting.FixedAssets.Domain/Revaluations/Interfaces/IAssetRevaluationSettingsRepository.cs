using Accounting.FixedAssets.Domain.Revaluations.Entities;

namespace Accounting.FixedAssets.Domain.Revaluations.Interfaces;

public interface IAssetRevaluationSettingsRepository
{
    Task<AssetRevaluationSettings?> GetByCompanyAndBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<AssetRevaluationSettings?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        AssetRevaluationSettings settings,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
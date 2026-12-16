using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipBudgetAlertRepository
{
    Task<FixedAssetCipBudgetAlert?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid alertId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipBudgetAlert>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipBudgetAlert?> GetUnacknowledgedByProjectAndTypeAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        string alertType,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipBudgetAlert>> GetUnacknowledgedUnresolvedAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken ct = default);

    Task AddAsync(
        FixedAssetCipBudgetAlert alert,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
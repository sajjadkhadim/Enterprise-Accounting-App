using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipPeriodCloseAuditRepository
{
    Task AddAsync(
        FixedAssetCipPeriodCloseAudit audit,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipPeriodCloseAudit>> GetByPeriodCloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
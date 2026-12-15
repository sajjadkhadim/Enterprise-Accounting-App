using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipPeriodReopeningRequestRepository
{
    Task<FixedAssetCipPeriodReopeningRequest?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid requestId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipPeriodReopeningRequest>> GetByPeriodCloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
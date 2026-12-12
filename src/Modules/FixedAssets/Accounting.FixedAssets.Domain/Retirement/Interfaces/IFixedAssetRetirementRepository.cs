using Accounting.FixedAssets.Domain.Retirement.Entities;

namespace Accounting.FixedAssets.Domain.Retirement.Interfaces;

public interface IFixedAssetRetirementRepository
{
    Task<FixedAssetRetirement?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetRetirement>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveRetirementAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetRetirement retirement,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
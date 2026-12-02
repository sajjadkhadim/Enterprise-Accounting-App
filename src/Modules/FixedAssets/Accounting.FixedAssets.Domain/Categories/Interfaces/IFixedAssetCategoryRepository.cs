using Accounting.FixedAssets.Domain.Categories.Entities;

namespace Accounting.FixedAssets.Domain.Categories.Interfaces;

public interface IFixedAssetCategoryRepository
{
    Task<FixedAssetCategory?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid categoryId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCategory category,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
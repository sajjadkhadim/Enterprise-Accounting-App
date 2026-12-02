using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Categories.Repositories;

public sealed class FixedAssetCategoryRepository : IFixedAssetCategoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetCategory?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetCategory>().FirstOrDefaultAsync(
            x => x.Id == categoryId &&
                 x.TenantId == tenantId &&
                 x.CompanyId == companyId &&
                 x.AccountingBookId == accountingBookId,
            cancellationToken);
    }

    public Task AddAsync(
        FixedAssetCategory category,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetCategory>().AddAsync(category, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
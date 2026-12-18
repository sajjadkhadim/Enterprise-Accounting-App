
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Quotations.Entities;
using Accounting.Purchasing.Domain.Quotations.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Quotations.Repositories;

public sealed class SupplierQuotationComparisonRepository
    : ISupplierQuotationComparisonRepository
{
    private readonly AppDbContext _context;

    public SupplierQuotationComparisonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierQuotationComparison?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierQuotationComparison>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == comparisonId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<SupplierQuotationComparison> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? requestForQuotationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<SupplierQuotationComparison>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId);

        if (requestForQuotationId.HasValue)
        {
            query = query.Where(
                x => x.RequestForQuotationId == requestForQuotationId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(x => x.Lines)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string comparisonNumber,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<SupplierQuotationComparison>()
            .AnyAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.ComparisonNumber == comparisonNumber,
                cancellationToken);
    }

    public async Task AddAsync(
        SupplierQuotationComparison comparison,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierQuotationComparison>()
            .AddAsync(comparison, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

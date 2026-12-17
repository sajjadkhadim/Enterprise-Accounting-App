
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Inventory.Domain.GoodsIssues.Entities;
using Accounting.Inventory.Domain.GoodsIssues.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.GoodsIssues.Repositories;

public class GoodsIssueRepository : IGoodsIssueRepository
{
    private readonly AppDbContext _context;

    public GoodsIssueRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GoodsIssue?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid issueId,
        CancellationToken ct = default)
    {
        return await _context.Set<GoodsIssue>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == issueId,
                ct);
    }

    public async Task<GoodsIssue?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string issueNumber,
        CancellationToken ct = default)
    {
        return await _context.Set<GoodsIssue>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.IssueNumber == issueNumber,
                ct);
    }

    public async Task<IReadOnlyList<GoodsIssue>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken ct = default)
    {
        return await _context.Set<GoodsIssue>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x => x.TenantId == tenantId
                        && x.CompanyId == companyId)
            .OrderByDescending(x => x.IssueDateUtc)
            .ThenBy(x => x.IssueNumber)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        GoodsIssue issue,
        CancellationToken ct = default)
    {
        await _context.Set<GoodsIssue>().AddAsync(issue, ct);
    }

    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}

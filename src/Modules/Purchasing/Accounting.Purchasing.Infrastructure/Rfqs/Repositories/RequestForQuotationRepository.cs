
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Rfqs.Entities;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Rfqs.Repositories;

public sealed class RequestForQuotationRepository : IRequestForQuotationRepository
{
    private readonly AppDbContext _context;

    public RequestForQuotationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RequestForQuotation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<RequestForQuotation>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == rfqId
                    && x.TenantId == tenantId
                    && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<RequestForQuotation>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<RequestForQuotation>()
            .Include(x => x.Lines)
            .Where(x => x.TenantId == tenantId && x.CompanyId == companyId)
            .OrderByDescending(x => x.RfqDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        RequestForQuotation rfq,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<RequestForQuotation>().AddAsync(rfq, cancellationToken);
    }

    public Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string rfqNumber,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<RequestForQuotation>()
            .AnyAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.RfqNumber == rfqNumber,
                cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

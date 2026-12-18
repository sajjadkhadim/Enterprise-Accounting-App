using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Quotations.Entities;
using Accounting.Purchasing.Domain.Quotations.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Quotations.Repositories;

public sealed class SupplierQuotationRepository : ISupplierQuotationRepository
{
    private readonly AppDbContext _context;

    public SupplierQuotationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierQuotation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierQuotation>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == quotationId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<SupplierQuotation?> GetByInvitationIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierQuotation>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.RfqSupplierInvitationId == invitationId
                     && x.TenantId == tenantId
                     && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<SupplierQuotation> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? rfqId,
        Guid? supplierId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<SupplierQuotation>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (rfqId.HasValue)
            query = query.Where(x => x.RequestForQuotationId == rfqId.Value);

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(x => x.Lines)
            .OrderByDescending(x => x.QuotationDateUtc)
            .ThenByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string quotationNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierQuotation>()
            .AnyAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.QuotationNumber == quotationNumber,
                cancellationToken);
    }

    public async Task AddAsync(
        SupplierQuotation quotation,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierQuotation>()
            .AddAsync(quotation, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
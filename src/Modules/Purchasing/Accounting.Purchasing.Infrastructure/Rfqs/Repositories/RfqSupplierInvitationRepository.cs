
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Rfqs.Entities;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Rfqs.Repositories;

public sealed class RfqSupplierInvitationRepository
    : IRfqSupplierInvitationRepository
{
    private readonly AppDbContext _context;

    public RfqSupplierInvitationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RfqSupplierInvitation?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invitationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<RfqSupplierInvitation>()
            .FirstOrDefaultAsync(
                x => x.Id == invitationId
                    && x.TenantId == tenantId
                    && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<RfqSupplierInvitation>> GetByRfqAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<RfqSupplierInvitation>()
            .Where(x => x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.RequestForQuotationId == rfqId)
            .OrderBy(x => x.InvitedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        Guid supplierId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<RfqSupplierInvitation>()
            .AnyAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.RequestForQuotationId == rfqId
                    && x.SupplierId == supplierId,
                cancellationToken);
    }

    public async Task AddAsync(
        RfqSupplierInvitation invitation,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<RfqSupplierInvitation>()
            .AddAsync(invitation, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

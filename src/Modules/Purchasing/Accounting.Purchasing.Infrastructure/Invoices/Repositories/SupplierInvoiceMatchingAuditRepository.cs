
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Invoices.Entities;
using Accounting.Purchasing.Domain.Invoices.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Invoices.Repositories;

public sealed class SupplierInvoiceMatchingAuditRepository
    : ISupplierInvoiceMatchingAuditRepository
{
    private readonly AppDbContext _context;

    public SupplierInvoiceMatchingAuditRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierInvoiceMatchingAudit?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid auditId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierInvoiceMatchingAudit>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.Id == auditId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<SupplierInvoiceMatchingAudit>> GetByInvoiceIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierInvoiceMatchingAudit>()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.SupplierInvoiceId == invoiceId)
            .OrderByDescending(x => x.MatchedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        SupplierInvoiceMatchingAudit audit,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierInvoiceMatchingAudit>()
            .AddAsync(audit, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

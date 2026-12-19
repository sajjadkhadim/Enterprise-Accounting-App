
using Accounting.Purchasing.Domain.Invoices.Entities;
using Accounting.Purchasing.Domain.Invoices.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Invoices.Repositories;

public sealed class SupplierInvoiceRepository : ISupplierInvoiceRepository
{
    private readonly AppDbContext _context;

    public SupplierInvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierInvoice?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierInvoice>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == invoiceId,
                cancellationToken);
    }

    public async Task<SupplierInvoice?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierInvoice>()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.Id == invoiceId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<SupplierInvoice>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId = null,
        string? invoiceNumber = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<SupplierInvoice>()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId);

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        if (!string.IsNullOrWhiteSpace(invoiceNumber))
        {
            var search = invoiceNumber.Trim();

            query = query.Where(x =>
                x.InvoiceNumber.Contains(search));
        }

        return await query
            .OrderByDescending(x => x.InvoiceDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        string invoiceNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierInvoice>()
            .AnyAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.SupplierId == supplierId
                     && x.InvoiceNumber == invoiceNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<SupplierInvoice>> GetByPurchaseOrderIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierInvoice>()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.PurchaseOrderId == purchaseOrderId)
            .OrderByDescending(x => x.InvoiceDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        SupplierInvoice invoice,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierInvoice>()
            .AddAsync(invoice, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

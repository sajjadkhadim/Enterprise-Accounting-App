using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetMaintenanceVendorInvoiceEmailHistoryRepository
    : IFixedAssetMaintenanceVendorInvoiceEmailHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceVendorInvoiceEmailHistoryRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoiceEmailHistory>>
        GetByInvoiceAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid invoiceId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendorInvoiceEmailHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InvoiceId == invoiceId)
            .OrderByDescending(x => x.SentAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceVendorInvoiceEmailHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetMaintenanceVendorInvoiceEmailHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
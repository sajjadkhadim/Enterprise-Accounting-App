using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository
    : IFixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoiceApprovalHistory>>
        GetByInvoiceAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid invoiceId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetMaintenanceVendorInvoiceApprovalHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InvoiceId == invoiceId)
            .OrderBy(x => x.ActionAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceVendorInvoiceApprovalHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<FixedAssetMaintenanceVendorInvoiceApprovalHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
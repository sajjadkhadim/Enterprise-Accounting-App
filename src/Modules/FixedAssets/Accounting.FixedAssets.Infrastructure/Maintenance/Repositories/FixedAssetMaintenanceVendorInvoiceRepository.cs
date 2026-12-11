using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceVendorInvoiceRepository
    : IFixedAssetMaintenanceVendorInvoiceRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceVendorInvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetMaintenanceVendorInvoice?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.Id == invoiceId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetByVendorAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid vendorId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId &&
                        x.CompanyId == companyId &&
                        x.AccountingBookId == accountingBookId &&
                        x.VendorId == vendorId)
            .OrderByDescending(x => x.InvoiceDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetByWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId &&
                        x.CompanyId == companyId &&
                        x.AccountingBookId == accountingBookId &&
                        x.WorkOrderId == workOrderId)
            .OrderByDescending(x => x.InvoiceDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>> GetFilteredAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        MaintenanceVendorInvoiceApprovalStatus? approvalStatus,
        Guid? vendorId,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        if (approvalStatus.HasValue)
            query = query.Where(x => x.ApprovalStatus == approvalStatus.Value);

        if (vendorId.HasValue)
            query = query.Where(x => x.VendorId == vendorId.Value);

        if (fromDate.HasValue)
            query = query.Where(x => x.InvoiceDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.InvoiceDate <= toDate.Value);

        return await query
            .OrderByDescending(x => x.InvoiceDate)
            .ThenBy(x => x.InvoiceNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoice>>
        GetOutstandingAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.ApprovalStatus == MaintenanceVendorInvoiceApprovalStatus.Approved &&
                x.PaidAmount < x.Amount)
            .OrderBy(x => x.DueDate ?? x.InvoiceDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetMaintenanceVendorInvoice?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .FromSqlInterpolated($"""
            SELECT *
            FROM fixed_asset_maintenance_vendor_invoices
            WHERE id = {invoiceId}
              AND tenant_id = {tenantId}
              AND company_id = {companyId}
              AND accounting_book_id = {accountingBookId}
            FOR UPDATE
            """)
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByInvoiceNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string invoiceNumber,
        Guid? excludeInvoiceId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedNumber = invoiceNumber.Trim().ToUpperInvariant();

        var query = _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .Where(x => x.TenantId == tenantId &&
                        x.CompanyId == companyId &&
                        x.AccountingBookId == accountingBookId &&
                        x.InvoiceNumber == normalizedNumber);

        if (excludeInvoiceId.HasValue)
            query = query.Where(x => x.Id != excludeInvoiceId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceVendorInvoice invoice,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetMaintenanceVendorInvoice>()
            .AddAsync(invoice, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceVendorInvoicePaymentRepository
    : IFixedAssetMaintenanceVendorInvoicePaymentRepository
{
    private readonly AppDbContext _dbContext;

    public FixedAssetMaintenanceVendorInvoicePaymentRepository(
        AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoicePayment>>
        GetByInvoiceAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid invoiceId,
            CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FixedAssetMaintenanceVendorInvoicePayment>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InvoiceId == invoiceId)
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.RecordedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceVendorInvoicePayment>>
    GetByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("FromDate cannot be later than ToDate.");

        return await _dbContext.Set<FixedAssetMaintenanceVendorInvoicePayment>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.PaymentDate >= fromDate &&
                x.PaymentDate <= toDate)
            .OrderBy(x => x.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> PaymentReferenceExistsAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string paymentReference,
        CancellationToken cancellationToken = default)
    {
        var normalizedReference = paymentReference.Trim().ToUpper();

        return await _dbContext.Set<FixedAssetMaintenanceVendorInvoicePayment>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.PaymentReference.ToUpper() == normalizedReference,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceVendorInvoicePayment payment,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<FixedAssetMaintenanceVendorInvoicePayment>()
            .AddAsync(payment, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
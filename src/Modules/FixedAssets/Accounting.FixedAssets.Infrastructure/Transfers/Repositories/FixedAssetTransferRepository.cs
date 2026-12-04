
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Transfers.Repositories;

public sealed class FixedAssetTransferRepository
    : IFixedAssetTransferRepository
{
    private readonly AppDbContext _context;

    public FixedAssetTransferRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<FixedAssetTransfer?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>()
            .FirstOrDefaultAsync(
                x => x.Id == transferId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public Task<FixedAssetTransfer?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_transfers
                WHERE id = {transferId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> HasActiveTransferAsync(
        Guid tenantId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>().AnyAsync(
            x => x.TenantId == tenantId &&
                 x.FixedAssetId == fixedAssetId &&
                 (x.Status == FixedAssetTransferStatus.Draft ||
                  x.Status == FixedAssetTransferStatus.Posted),
            cancellationToken);
    }

    public Task<bool> HasPostedTransfersAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.FixedAssetId == fixedAssetId &&
                     x.TransferDate > date &&
                     x.Status == FixedAssetTransferStatus.Posted,
                cancellationToken);
    }

    public Task<bool> HasPendingTransfersAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FixedAssetId == fixedAssetId &&
                x.TransferDate > date &&
                (x.Status == FixedAssetTransferStatus.PendingApproval ||
                 x.Status == FixedAssetTransferStatus.Approved),
                cancellationToken);
    }

    public Task AddAsync(
        FixedAssetTransfer transfer,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<FixedAssetTransfer>()
            .AddAsync(transfer, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

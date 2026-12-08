using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.PhysicalVerification.Repositories;

public sealed class FixedAssetPhysicalVerificationRepository
    : IFixedAssetPhysicalVerificationRepository
{
    private readonly AppDbContext _context;

    public FixedAssetPhysicalVerificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetPhysicalVerification?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetPhysicalVerification>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == verificationId,
                cancellationToken);
    }

    public async Task<FixedAssetPhysicalVerification?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetPhysicalVerification>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_physical_verifications
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                  AND id = {verificationId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByReferenceNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string referenceNumber,
        CancellationToken cancellationToken = default)
    {
        var normalizedReference = referenceNumber.Trim().ToUpperInvariant();

        return await _context.Set<FixedAssetPhysicalVerification>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.ReferenceNumber == normalizedReference,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetPhysicalVerification verification,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetPhysicalVerification>()
            .AddAsync(verification, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
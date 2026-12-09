
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsuranceClaimRepository
    : IFixedAssetInsuranceClaimRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsuranceClaimRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetInsuranceClaim?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceClaim>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == claimId,
                cancellationToken);
    }

    public async Task<FixedAssetInsuranceClaim?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceClaim>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_insurance_claims
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                  AND id = {claimId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceClaim>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceClaim>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InsurancePolicyId == policyId)
            .OrderByDescending(x => x.ClaimDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceClaim>>
    GetByAccountingBookAndDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        return await _context.Set<FixedAssetInsuranceClaim>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.ClaimDate >= fromDate &&
                x.ClaimDate <= toDate)
            .OrderBy(x => x.ClaimDate)
            .ThenBy(x => x.ClaimNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByClaimNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string claimNumber,
        CancellationToken cancellationToken = default)
    {
        var normalizedNumber = claimNumber.Trim().ToUpperInvariant();

        return await _context.Set<FixedAssetInsuranceClaim>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.ClaimNumber == normalizedNumber,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsuranceClaim claim,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceClaim>()
            .AddAsync(claim, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

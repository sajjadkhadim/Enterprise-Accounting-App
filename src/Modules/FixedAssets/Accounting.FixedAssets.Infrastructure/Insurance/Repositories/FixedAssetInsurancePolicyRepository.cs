
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsurancePolicyRepository
    : IFixedAssetInsurancePolicyRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsurancePolicyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetInsurancePolicy?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsurancePolicy>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == policyId,
                cancellationToken);
    }

    public async Task<FixedAssetInsurancePolicy?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsurancePolicy>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_insurance_policies
                WHERE tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                  AND id = {policyId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByPolicyNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string policyNumber,
        CancellationToken cancellationToken = default)
    {
        var normalizedNumber = policyNumber.Trim().ToUpperInvariant();

        return await _context.Set<FixedAssetInsurancePolicy>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.PolicyNumber == normalizedNumber,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsurancePolicy>> GetExpiredActivePoliciesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly currentDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsurancePolicy>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == Accounting.FixedAssets.Domain.Insurance.Enums.InsurancePolicyStatus.Active &&
                x.PolicyEndDate < currentDate)
            .OrderBy(x => x.PolicyEndDate)
            .ToListAsync(cancellationToken);
    }


    public async Task<IReadOnlyList<FixedAssetInsurancePolicy>> GetByStatusAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Accounting.FixedAssets.Domain.Insurance.Enums.InsurancePolicyStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsurancePolicy>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == status)
            .OrderBy(x => x.PolicyNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsurancePolicy>> GetExpiringPoliciesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (toDate < fromDate)
            throw new ArgumentException("End date cannot be earlier than start date.");

        return await _context.Set<FixedAssetInsurancePolicy>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == Accounting.FixedAssets.Domain.Insurance.Enums.InsurancePolicyStatus.Active &&
                x.PolicyEndDate >= fromDate &&
                x.PolicyEndDate <= toDate)
            .OrderBy(x => x.PolicyEndDate)
            .ThenBy(x => x.PolicyNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsurancePolicy policy,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsurancePolicy>()
            .AddAsync(policy, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

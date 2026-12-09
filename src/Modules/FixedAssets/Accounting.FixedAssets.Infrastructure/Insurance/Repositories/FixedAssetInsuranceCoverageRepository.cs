
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsuranceCoverageRepository
    : IFixedAssetInsuranceCoverageRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsuranceCoverageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetInsuranceCoverage?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid coverageId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceCoverage>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == coverageId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceCoverage>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceCoverage>()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InsurancePolicyId == policyId)
            .OrderBy(x => x.FixedAssetId)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetInsuranceCoverage?> GetByPolicyAndAssetAsync(
        Guid tenantId,
        Guid policyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceCoverage>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.InsurancePolicyId == policyId &&
                x.FixedAssetId == fixedAssetId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceCoverage>>
        GetByAccountingBookAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceCoverage>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderBy(x => x.InsurancePolicyId)
            .ThenBy(x => x.FixedAssetId)
            .ToListAsync(cancellationToken);
    }
    public async Task<bool> ExistsForAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceCoverage>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InsurancePolicyId == policyId &&
                x.FixedAssetId == fixedAssetId,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsuranceCoverage coverage,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceCoverage>()
            .AddAsync(coverage, cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<FixedAssetInsuranceCoverage> coverages,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceCoverage>()
            .AddRangeAsync(coverages, cancellationToken);
    }

    public Task RemoveAsync(
        FixedAssetInsuranceCoverage coverage,
        CancellationToken cancellationToken = default)
    {
        _context.Set<FixedAssetInsuranceCoverage>().Remove(coverage);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

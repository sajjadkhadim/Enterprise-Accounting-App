
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsuranceAuditLogRepository
    : IFixedAssetInsuranceAuditLogRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsuranceAuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetInsuranceAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceAuditLog>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InsurancePolicyId == policyId)
            .OrderBy(x => x.PerformedAtUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceAuditLog>> GetByClaimAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InsuranceClaimId == claimId)
            .OrderBy(x => x.PerformedAtUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceAuditLog>> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderBy(x => x.PerformedAtUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}

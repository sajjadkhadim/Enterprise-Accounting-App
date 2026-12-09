using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsuranceRenewalHistoryRepository
    : IFixedAssetInsuranceRenewalHistoryRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsuranceRenewalHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceRenewalHistory>>
        GetByOriginalPolicyAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid originalPolicyId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceRenewalHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.OriginalPolicyId == originalPolicyId)
            .OrderByDescending(x => x.RenewedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsuranceRenewalHistory>>
        GetByRenewedPolicyAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid renewedPolicyId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsuranceRenewalHistory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.RenewedPolicyId == renewedPolicyId)
            .OrderByDescending(x => x.RenewedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsuranceRenewalHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsuranceRenewalHistory>()
            .AddAsync(history, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
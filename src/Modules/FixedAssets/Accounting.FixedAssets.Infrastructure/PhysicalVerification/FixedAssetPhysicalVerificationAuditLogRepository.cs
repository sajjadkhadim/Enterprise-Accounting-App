using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.PhysicalVerification.Repositories;

public sealed class FixedAssetPhysicalVerificationAuditLogRepository
    : IFixedAssetPhysicalVerificationAuditLogRepository
{
    private readonly AppDbContext _context;

    public FixedAssetPhysicalVerificationAuditLogRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        FixedAssetPhysicalVerificationAuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetPhysicalVerificationAuditLog>()
            .AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetPhysicalVerificationAuditLog>>
        GetByVerificationAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid verificationId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetPhysicalVerificationAuditLog>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.VerificationId == verificationId)
            .OrderBy(x => x.PerformedAtUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
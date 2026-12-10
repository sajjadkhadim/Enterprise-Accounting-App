
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;

public sealed class FixedAssetMaintenanceNotificationRecipientRepository
    : IFixedAssetMaintenanceNotificationRecipientRepository
{
    private readonly AppDbContext _context;

    public FixedAssetMaintenanceNotificationRecipientRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FixedAssetMaintenanceNotificationRecipient>>
        GetByAccountingBookAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetMaintenanceNotificationRecipient>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId)
            .OrderBy(x => x.UserId)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetMaintenanceNotificationRecipient?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid recipientId,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetMaintenanceNotificationRecipient>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == recipientId,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetMaintenanceNotificationRecipient recipient,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<FixedAssetMaintenanceNotificationRecipient>()
            .AddAsync(recipient, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

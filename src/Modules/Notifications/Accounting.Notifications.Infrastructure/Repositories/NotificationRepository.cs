using Accounting.Infrastructure.Persistence.Context;
using Accounting.Notifications.Domain.Entities;
using Accounting.Notifications.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Notifications.Infrastructure.Repositories;

public sealed class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _context;

    public NotificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Notification?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid notificationId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<Notification>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.CompanyId == companyId
                     && x.Id == notificationId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        bool unreadOnly,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Notification>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.RecipientUserId == userId);

        if (unreadOnly)
        {
            query = query.Where(x => x.ReadAtUtc == null);
        }

        return await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip(Math.Max(0, skip))
            .Take(Math.Clamp(take, 1, 100))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Notification>> GetPendingAsync(
        DateTime asOfUtc,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Notification>()
            .Where(x =>
                x.Status == Domain.Enums.NotificationStatus.Pending
                && (x.ScheduledAtUtc == null || x.ScheduledAtUtc <= asOfUtc))
            .OrderBy(x => x.ScheduledAtUtc)
            .ThenBy(x => x.CreatedAtUtc)
            .Take(Math.Clamp(take, 1, 500))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByDeduplicationKeyAsync(
        Guid tenantId,
        string deduplicationKey,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<Notification>()
            .AnyAsync(
                x => x.TenantId == tenantId
                     && x.DeduplicationKey == deduplicationKey,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Notification>> GetByReferenceAsync(
        Guid tenantId,
        Guid companyId,
        string referenceType,
        Guid referenceId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Notification>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.ReferenceType == referenceType &&
                x.ReferenceId == referenceId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Notification>> GetByReferenceTypeAsync(
        Guid tenantId,
        Guid companyId,
        string referenceType,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Notification>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.ReferenceType == referenceType)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Notification notification,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<Notification>()
            .AddAsync(notification, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
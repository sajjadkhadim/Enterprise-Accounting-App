using Accounting.Infrastructure.Persistence.Context;
using Accounting.Notifications.Domain.Entities;
using Accounting.Notifications.Domain.Enums;
using Accounting.Notifications.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Notifications.Infrastructure.Repositories;

public sealed class NotificationPreferenceRepository
    : INotificationPreferenceRepository
{
    private readonly AppDbContext _context;

    public NotificationPreferenceRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<NotificationPreference?> GetAsync(
        Guid tenantId,
        Guid userId,
        NotificationType type,
        NotificationChannel channel,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<NotificationPreference>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                     && x.UserId == userId
                     && x.Type == type
                     && x.Channel == channel,
                cancellationToken);
    }

    public async Task AddAsync(
        NotificationPreference preference,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<NotificationPreference>()
            .AddAsync(preference, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
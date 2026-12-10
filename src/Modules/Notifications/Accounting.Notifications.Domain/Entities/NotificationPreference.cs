using Accounting.Domain.Common.Entities;
using Accounting.Notifications.Domain.Enums;

namespace Accounting.Notifications.Domain.Entities;

public sealed class NotificationPreference : TenantEntity
{
    public Guid UserId { get; private set; }

    public NotificationType Type { get; private set; }
    public NotificationChannel Channel { get; private set; }

    public bool IsEnabled { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private NotificationPreference() { }

    public NotificationPreference(
        Guid tenantId,
        Guid userId,
        NotificationType type,
        NotificationChannel channel,
        bool isEnabled = true)
    {
        if (tenantId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException("Tenant and user IDs are required.");

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        if (!Enum.IsDefined(channel))
            throw new ArgumentOutOfRangeException(nameof(channel));

        UserId = userId;
        Type = type;
        Channel = channel;
        IsEnabled = isEnabled;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Enable()
    {
        IsEnabled = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Disable()
    {
        IsEnabled = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
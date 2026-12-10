using Accounting.Domain.Common.Entities;
using Accounting.Notifications.Domain.Enums;

namespace Accounting.Notifications.Domain.Entities;

public sealed class Notification : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid RecipientUserId { get; private set; }

    public NotificationType Type { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public NotificationStatus Status { get; private set; }

    public string Title { get; private set; } = null!;
    public string Message { get; private set; } = null!;

    public string? ReferenceType { get; private set; }
    public Guid? ReferenceId { get; private set; }

    public string? DeduplicationKey { get; private set; }

    public DateTime? ScheduledAtUtc { get; private set; }
    public DateTime? SentAtUtc { get; private set; }
    public DateTime? ReadAtUtc { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Notification() { }

    public Notification(
        Guid tenantId,
        Guid companyId,
        Guid recipientUserId,
        NotificationType type,
        NotificationChannel channel,
        string title,
        string message,
        string? referenceType = null,
        Guid? referenceId = null,
        string? deduplicationKey = null,
        DateTime? scheduledAtUtc = null) : base(tenantId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            recipientUserId == Guid.Empty)
            throw new ArgumentException("Required identifiers cannot be empty.");

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        if (!Enum.IsDefined(channel))
            throw new ArgumentOutOfRangeException(nameof(channel));

        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
            throw new ArgumentException("Title is required and cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(message) || message.Length > 4000)
            throw new ArgumentException("Message is required and cannot exceed 4000 characters.");

        if (referenceType?.Length > 100)
            throw new ArgumentException("Reference type cannot exceed 100 characters.");

        if (deduplicationKey?.Length > 200)
            throw new ArgumentException("Deduplication key cannot exceed 200 characters.");

        CompanyId = companyId;
        RecipientUserId = recipientUserId;
        Type = type;
        Channel = channel;
        Status = NotificationStatus.Pending;
        Title = title.Trim();
        Message = message.Trim();
        ReferenceType = referenceType?.Trim();
        ReferenceId = referenceId;
        DeduplicationKey = deduplicationKey?.Trim();
        ScheduledAtUtc = scheduledAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsProcessing()
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException("Only pending notifications can be processed.");

        Status = NotificationStatus.Processing;
    }

    public void MarkAsSent()
    {
        if (Status != NotificationStatus.Processing)
            throw new InvalidOperationException("Only processing notifications can be marked as sent.");

        Status = NotificationStatus.Sent;
        SentAtUtc = DateTime.UtcNow;
        FailureReason = null;
    }

    public void MarkAsFailed(string reason)
    {
        if (Status != NotificationStatus.Processing)
            throw new InvalidOperationException("Only processing notifications can be marked as failed.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Failure reason is required.", nameof(reason));

        Status = NotificationStatus.Failed;
        FailureReason = reason.Trim();
    }

    public void MarkAsRead()
    {
        if (Channel != NotificationChannel.InApp)
            throw new InvalidOperationException("Only in-app notifications can be marked as read.");

        if (Status != NotificationStatus.Sent)
            throw new InvalidOperationException("Only sent notifications can be marked as read.");

        ReadAtUtc ??= DateTime.UtcNow;
    }

    public void Retry()
    {
        if (Status != NotificationStatus.Failed)
            throw new InvalidOperationException("Only failed notifications can be retried.");

        Status = NotificationStatus.Pending;
        FailureReason = null;
        SentAtUtc = null;
    }

    public void Cancel()
    {
        if (Status is NotificationStatus.Sent or NotificationStatus.Cancelled)
            throw new InvalidOperationException("This notification cannot be cancelled.");

        Status = NotificationStatus.Cancelled;
    }
}
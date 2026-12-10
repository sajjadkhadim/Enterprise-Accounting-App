using Accounting.Notifications.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Notifications.Infrastructure.Configurations;

public sealed class NotificationConfiguration
    : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).HasConversion<int>();
        builder.Property(x => x.Channel).HasConversion<int>();
        builder.Property(x => x.Status).HasConversion<int>();

        builder.Property(x => x.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Message)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(x => x.ReferenceType).HasMaxLength(100);
        builder.Property(x => x.DeduplicationKey).HasMaxLength(200);
        builder.Property(x => x.FailureReason).HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.RecipientUserId,
            x.CreatedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.RecipientUserId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.Status,
            x.ScheduledAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.DeduplicationKey
        })
        .IsUnique()
        .HasFilter("deduplication_key IS NOT NULL");
    }
}
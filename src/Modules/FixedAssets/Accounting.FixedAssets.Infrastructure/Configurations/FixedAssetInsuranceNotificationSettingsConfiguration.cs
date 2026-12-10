using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceNotificationSettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceNotificationSettings>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetInsuranceNotificationSettings> builder)
    {
        builder.ToTable("fixed_asset_insurance_notification_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RenewalRemindersEnabled)
            .IsRequired();

        builder.Property(x => x.FirstReminderDays).IsRequired();
        builder.Property(x => x.SecondReminderDays).IsRequired();
        builder.Property(x => x.ThirdReminderDays).IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId
        }).IsUnique();

        builder.HasMany(x => x.Recipients)
            .WithOne()
            .HasForeignKey(x => x.NotificationSettingsId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
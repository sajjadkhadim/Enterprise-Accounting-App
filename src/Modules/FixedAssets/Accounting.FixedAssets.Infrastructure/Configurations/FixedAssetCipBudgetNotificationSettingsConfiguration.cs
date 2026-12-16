using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetCipBudgetNotificationSettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetCipBudgetNotificationSettings>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCipBudgetNotificationSettings> builder)
    {
        builder.ToTable("fixed_asset_cip_budget_notification_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.NotificationsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(x => new { x.TenantId, x.CompanyId })
            .IsUnique();

        builder.HasMany(x => x.Recipients)
            .WithOne()
            .HasForeignKey(x => x.SettingsId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
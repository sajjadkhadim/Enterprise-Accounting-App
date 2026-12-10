
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceNotificationSettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceNotificationSettings>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetMaintenanceNotificationSettings> builder)
    {
        builder.ToTable("fixed_asset_maintenance_notification_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.IsEnabled)
            .IsRequired();

        builder.Property(x => x.DaysBeforeDue)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .IsUnique();
    }
}

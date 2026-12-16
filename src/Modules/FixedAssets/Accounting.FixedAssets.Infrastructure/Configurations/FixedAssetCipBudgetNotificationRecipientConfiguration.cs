using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetCipBudgetNotificationRecipientConfiguration
    : IEntityTypeConfiguration<FixedAssetCipBudgetNotificationRecipient>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCipBudgetNotificationRecipient> builder)
    {
        builder.ToTable("fixed_asset_cip_budget_notification_recipients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.SettingsId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.SettingsId, x.UserId })
            .IsUnique();

        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.UserId });
    }
}
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceNotificationRecipientConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceNotificationRecipient>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetInsuranceNotificationRecipient> builder)
    {
        builder.ToTable("fixed_asset_insurance_notification_recipients");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.NotificationSettingsId,
            x.UserId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.UserId
        });
    }
}
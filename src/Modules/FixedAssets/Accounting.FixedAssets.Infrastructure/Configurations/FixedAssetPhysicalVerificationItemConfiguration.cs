using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetPhysicalVerificationItemConfiguration
    : IEntityTypeConfiguration<FixedAssetPhysicalVerificationItem>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetPhysicalVerificationItem> builder)
    {
        builder.ToTable("fixed_asset_physical_verification_items");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AssetCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.AssetName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ExpectedLocation)
            .HasMaxLength(250);

        builder.Property(x => x.ActualLocation)
            .HasMaxLength(250);

        builder.Property(x => x.Result)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.ConditionNotes)
            .HasMaxLength(1000);

        builder.Property(x => x.VerificationNotes)
            .HasMaxLength(1000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.VerificationId,
            x.FixedAssetId
        })
        .IsUnique()
        .HasFilter("fixed_asset_id IS NOT NULL")
        .HasDatabaseName(
            "ux_fixed_asset_physical_verification_items_asset");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.VerificationId,
            x.Result
        })
        .HasDatabaseName(
            "ix_fixed_asset_physical_verification_items_result");

        builder.HasOne<FixedAssetPhysicalVerification>()
            .WithMany()
            .HasForeignKey(x => x.VerificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
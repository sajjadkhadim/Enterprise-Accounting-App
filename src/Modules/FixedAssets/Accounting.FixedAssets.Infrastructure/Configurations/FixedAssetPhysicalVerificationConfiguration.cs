using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetPhysicalVerificationConfiguration
    : IEntityTypeConfiguration<FixedAssetPhysicalVerification>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetPhysicalVerification> builder)
    {
        builder.ToTable("fixed_asset_physical_verifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.VerificationDate)
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.ReferenceNumber
        })
        .IsUnique()
        .HasDatabaseName(
            "ux_fixed_asset_physical_verifications_reference");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status
        })
        .HasDatabaseName(
            "ix_fixed_asset_physical_verifications_status");
    }
}
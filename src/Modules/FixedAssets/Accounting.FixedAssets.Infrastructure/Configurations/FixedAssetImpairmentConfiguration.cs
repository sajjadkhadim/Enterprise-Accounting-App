
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetImpairmentConfiguration
    : IEntityTypeConfiguration<FixedAssetImpairment>
{
    public void Configure(EntityTypeBuilder<FixedAssetImpairment> builder)
    {
        builder.ToTable("fixed_asset_impairments", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_impairments_carrying_amount",
                "carrying_amount_before > 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_impairments_recoverable_amount",
                "recoverable_amount >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_impairments_impairment_amount",
                "impairment_amount >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();
        builder.Property(x => x.FixedAssetId).IsRequired();

        builder.Property(x => x.ImpairmentType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.AssessmentDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.CarryingAmountBefore)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.RecoverableAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ImpairmentAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status
        });

        builder.HasOne<Accounting.FixedAssets.Domain.Assets.Entities.FixedAsset>()
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

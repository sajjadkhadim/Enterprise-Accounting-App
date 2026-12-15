using Accounting.FixedAssets.Domain.Categories.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetCategoryConfiguration : IEntityTypeConfiguration<FixedAssetCategory>
{
    public void Configure(EntityTypeBuilder<FixedAssetCategory> builder)
    {
        builder.ToTable("fixed_asset_categories", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_categories_useful_life",
                "default_useful_life_months > 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_categories_residual_percentage",
                "default_residual_value_percentage >= 0 AND default_residual_value_percentage <= 100");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.AssetAccountId)
            .IsRequired();

        builder.Property(x => x.ConstructionInProgressAccountId)
            .IsRequired();

        builder.Property(x => x.AccumulatedDepreciationAccountId)
            .IsRequired();

        builder.Property(x => x.DepreciationExpenseAccountId)
            .IsRequired();

        builder.Property(x => x.DefaultDepreciationMethod)
            .IsRequired();

        builder.Property(x => x.DefaultResidualValuePercentage)
            .HasPrecision(7, 4);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired(false);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Code
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.IsActive
        });
    }
}
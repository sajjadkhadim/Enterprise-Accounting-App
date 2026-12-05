
using Accounting.FixedAssets.Domain.Budgets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetBudgetLineConfiguration
    : IEntityTypeConfiguration<FixedAssetBudgetLine>
{
    public void Configure(EntityTypeBuilder<FixedAssetBudgetLine> builder)
    {
        builder.ToTable("fixed_asset_budget_lines", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_budget_lines_quantity",
                "planned_quantity > 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_budget_lines_unit_amount",
                "unit_budget_amount > 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_budget_lines_total_amount",
                "total_budget_amount > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BudgetId)
            .HasColumnName("budget_id")
            .IsRequired();

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.ExpectedAcquisitionDate)
            .HasColumnName("expected_acquisition_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.PlannedQuantity)
            .HasColumnName("planned_quantity")
            .IsRequired();

        builder.Property(x => x.UnitBudgetAmount)
            .HasColumnName("unit_budget_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.TotalBudgetAmount)
            .HasColumnName("total_budget_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne<FixedAssetBudget>()
            .WithMany()
            .HasForeignKey(x => x.BudgetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BudgetId
        })
        .HasDatabaseName("ix_fixed_asset_budget_lines_budget");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CategoryId
        })
        .HasDatabaseName("ix_fixed_asset_budget_lines_category");
    }
}


using Accounting.FixedAssets.Domain.Budgets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetBudgetConfiguration
    : IEntityTypeConfiguration<FixedAssetBudget>
{
    public void Configure(EntityTypeBuilder<FixedAssetBudget> builder)
    {
        builder.ToTable("fixed_asset_budgets", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_budgets_fiscal_year",
                "fiscal_year BETWEEN 2000 AND 9999");

            table.HasCheckConstraint(
                "ck_fixed_asset_budgets_dates",
                "start_date <= end_date");

            table.HasCheckConstraint(
                "ck_fixed_asset_budgets_amount",
                "total_budget_amount > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .HasColumnName("accounting_book_id")
            .IsRequired();

        builder.Property(x => x.BudgetCode)
            .HasColumnName("budget_code")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(x => x.FiscalYear)
            .HasColumnName("fiscal_year")
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.TotalBudgetAmount)
            .HasColumnName("total_budget_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .HasColumnName("created_by_user_id")
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.ApprovedByUserId)
            .HasColumnName("approved_by_user_id");

        builder.Property(x => x.ApprovedAtUtc)
            .HasColumnName("approved_at_utc");

        builder.Property(x => x.ClosedAtUtc)
            .HasColumnName("closed_at_utc");

        builder.Property(x => x.CancelledAtUtc)
            .HasColumnName("cancelled_at_utc");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.BudgetCode
        })
        .IsUnique()
        .HasDatabaseName("ux_fixed_asset_budgets_code");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FiscalYear,
            x.Status
        })
        .HasDatabaseName("ix_fixed_asset_budgets_year_status");
    }
}

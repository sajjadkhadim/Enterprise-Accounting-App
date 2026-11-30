
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class ForecastAdjustmentConfiguration
    : IEntityTypeConfiguration<ForecastAdjustment>
{
    public void Configure(EntityTypeBuilder<ForecastAdjustment> builder)
    {
        builder.ToTable("forecast_adjustments", table =>
        {
            table.HasCheckConstraint(
                "ck_forecast_adjustments_amount",
                "amount > 0");

            table.HasCheckConstraint(
                "ck_forecast_adjustments_adjustment_type",
                "adjustment_type IN (1, 2)");

            table.HasCheckConstraint(
                "ck_forecast_adjustments_status",
                "status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reference)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.AdjustmentType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(x => x.ExpectedDate)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.ApprovedAtUtc);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Reference
        })
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status,
            x.ExpectedDate
        });

        builder.HasOne<Accounting.Domain.GeneralLedger.Entities.AccountingBook>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.AccountingBookId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Accounting.Domain.Organization.Entities.Company>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Optional bank account relationship.
        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.BankAccountId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

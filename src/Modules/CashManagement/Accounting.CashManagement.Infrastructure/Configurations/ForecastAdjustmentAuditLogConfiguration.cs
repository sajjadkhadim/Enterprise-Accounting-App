
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class ForecastAdjustmentAuditLogConfiguration
    : IEntityTypeConfiguration<ForecastAdjustmentAuditLog>
{
    public void Configure(EntityTypeBuilder<ForecastAdjustmentAuditLog> builder)
    {
        builder.ToTable("forecast_adjustment_audit_logs", table =>
        {
            table.HasCheckConstraint(
                "ck_forecast_adjustment_audit_logs_previous_status",
                "previous_status > 0");

            table.HasCheckConstraint(
                "ck_forecast_adjustment_audit_logs_new_status",
                "new_status > 0");

            table.HasCheckConstraint(
                "ck_forecast_adjustment_audit_logs_action",
                "length(action) > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AdjustmentReference)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Action)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.PreviousStatus)
            .IsRequired();

        builder.Property(x => x.NewStatus)
            .IsRequired();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.Property(x => x.Comments)
            .HasMaxLength(1000);

        builder.HasOne<ForecastAdjustment>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.ForecastAdjustmentId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ForecastAdjustmentId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PerformedByUserId
        });
    }
}


using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceWorkOrderConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceWorkOrder>
{
    public void Configure(EntityTypeBuilder<FixedAssetMaintenanceWorkOrder> builder)
    {
        builder.ToTable("fixed_asset_maintenance_work_orders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.WorkOrderNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.MaintenanceType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Priority)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.VendorId)
            .IsRequired(false);

        builder.Property(x => x.VendorName)
            .HasMaxLength(200);

        builder.Property(x => x.VendorContact)
            .HasMaxLength(200);

        builder.Property(x => x.ScheduledDate)
            .IsRequired();

        builder.Property(x => x.StartedDate);

        builder.Property(x => x.CompletedDate);

        builder.Property(x => x.EstimatedCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ActualCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.CompletionNotes)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.WorkOrderNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.ScheduledDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status,
            x.ScheduledDate
        });

        builder.HasOne<FixedAssetMaintenanceVendor>()
            .WithMany()
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

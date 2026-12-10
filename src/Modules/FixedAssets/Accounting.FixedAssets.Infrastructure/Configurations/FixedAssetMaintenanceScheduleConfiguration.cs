
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceScheduleConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceSchedule>
{
    public void Configure(EntityTypeBuilder<FixedAssetMaintenanceSchedule> builder)
    {
        builder.ToTable("fixed_asset_maintenance_schedules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ScheduleName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.MaintenanceType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Priority)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.IntervalInDays)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.NextDueDate);

        builder.Property(x => x.LastCompletedDate);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.IsActive
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.NextDueDate
        });
    }
}

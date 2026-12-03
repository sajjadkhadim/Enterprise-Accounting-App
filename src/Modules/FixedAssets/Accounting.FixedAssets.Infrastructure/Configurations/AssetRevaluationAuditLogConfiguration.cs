using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class AssetRevaluationAuditLogConfiguration
    : IEntityTypeConfiguration<AssetRevaluationAuditLog>
{
    public void Configure(EntityTypeBuilder<AssetRevaluationAuditLog> builder)
    {
        builder.ToTable("fixed_asset_revaluation_audit_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Action)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.Property(x => x.PreviousCarryingValue)
            .HasPrecision(18, 2);

        builder.Property(x => x.NewCarryingValue)
            .HasPrecision(18, 2);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.RevaluationId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.PerformedByUserId
        });
    }
}
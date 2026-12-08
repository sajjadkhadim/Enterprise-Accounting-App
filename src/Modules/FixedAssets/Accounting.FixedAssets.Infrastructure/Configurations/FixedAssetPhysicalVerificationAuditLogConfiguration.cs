using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetPhysicalVerificationAuditLogConfiguration
    : IEntityTypeConfiguration<FixedAssetPhysicalVerificationAuditLog>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetPhysicalVerificationAuditLog> builder)
    {
        builder.ToTable("fixed_asset_physical_verification_audit_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Action)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.PreviousValue)
            .HasMaxLength(4000);

        builder.Property(x => x.NewValue)
            .HasMaxLength(4000);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.VerificationId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.VerificationItemId
        });
    }
}
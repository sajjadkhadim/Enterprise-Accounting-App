
using Accounting.FixedAssets.Domain.Leases.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetLeaseConfiguration : IEntityTypeConfiguration<FixedAssetLease>
{
    public void Configure(EntityTypeBuilder<FixedAssetLease> builder)
    {
        builder.ToTable("fixed_asset_leases");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LeaseNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.LessorName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.PeriodicPayment).HasPrecision(19, 4);
        builder.Property(x => x.DiscountRate).HasPrecision(12, 8);
        builder.Property(x => x.InitialDirectCosts).HasPrecision(19, 4);
        builder.Property(x => x.LeaseIncentives).HasPrecision(19, 4);
        builder.Property(x => x.InitialRestorationCost).HasPrecision(19, 4);
        builder.Property(x => x.PurchaseOptionAmount).HasPrecision(19, 4);
        // builder.Property(x => x.TerminationPenalty).HasPrecision(19, 4);
        builder.Property(x => x.InitialLeaseLiability).HasPrecision(19, 4);
        builder.Property(x => x.InitialRightOfUseAsset).HasPrecision(19, 4);

        builder.Property(x => x.Classification).HasConversion<int>();
        builder.Property(x => x.Status).HasConversion<int>();
        builder.Property(x => x.PaymentFrequency).HasConversion<int>();
        builder.Property(x => x.PaymentTiming).HasConversion<int>();
        builder.Property(x => x.DiscountRateType).HasConversion<int>();
        builder.Property(x => x.TerminationReason).HasConversion<int>();

        builder.HasIndex(x => new { x.TenantId, x.LeaseNumber }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.AccountingBookId, x.Status });
        builder.HasIndex(x => new { x.TenantId, x.CompanyId, x.AccountingBookId, x.FixedAssetId });
    }
}

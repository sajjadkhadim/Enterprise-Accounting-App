using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public class FixedAssetCipCapitalizationApprovalConfiguration
    : IEntityTypeConfiguration<FixedAssetCipCapitalizationApproval>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCipCapitalizationApproval> builder)
    {
        builder.ToTable("fixed_asset_cip_capitalization_approvals");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RequestedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("AED");

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("Pending");

        builder.Property(x => x.ReviewComments)
            .HasMaxLength(2000);

        builder.Property(x => x.CapitalizedFixedAssetId);

        builder.Property(x => x.ConsumedAtUtc);

        builder.Property(x => x.CapitalizationJournalEntryId);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CipProjectId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.RequestedAtUtc
        });

        builder.HasIndex(x => x.CapitalizedFixedAssetId)
            .IsUnique()
            .HasFilter("capitalized_fixed_asset_id IS NOT NULL");
    }
}
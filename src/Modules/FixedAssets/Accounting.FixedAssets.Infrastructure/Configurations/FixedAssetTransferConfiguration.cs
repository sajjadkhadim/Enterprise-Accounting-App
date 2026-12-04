
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetTransferConfiguration
    : IEntityTypeConfiguration<FixedAssetTransfer>
{
    public void Configure(EntityTypeBuilder<FixedAssetTransfer> builder)
    {
        builder.ToTable("fixed_asset_transfers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(500);

        builder.Property(x => x.ToCategoryId)
            .IsRequired(false);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.JournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.SourceJournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.DestinationJournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.SourceReversalJournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.DestinationReversalJournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.PostedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.ReversedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.CancelledAtUtc)
            .IsRequired(false);

        builder.Property(x => x.ValuationMethod)
            .HasConversion<int>()
            .HasColumnName("valuation_method")
            .IsRequired();

        builder.Property(x => x.TransferValue)
            .HasColumnName("transfer_value")
            .HasPrecision(18, 2);

        builder.HasOne<Domain.Assets.Entities.FixedAsset>()
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FixedAssetCategory>()
            .WithMany()
            .HasForeignKey(x => x.ToCategoryId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.TransferDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.FixedAssetId,
            x.Status
        });
    }
}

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

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Accounting.FixedAssets.Domain.Assets.Entities.FixedAsset>()
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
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
    }
}
using Accounting.Inventory.Domain.Accounting.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryGlAccountMappingConfiguration
    : IEntityTypeConfiguration<InventoryGlAccountMapping>
{
    public void Configure(
        EntityTypeBuilder<InventoryGlAccountMapping> builder)
    {
        builder.ToTable("inventory_gl_account_mappings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.InventoryAssetAccountId)
            .IsRequired();

        builder.Property(x => x.CostOfGoodsSoldAccountId)
            .IsRequired();

        builder.Property(x => x.GoodsReceivedNotInvoicedAccountId)
            .IsRequired();

        builder.Property(x => x.InventoryAdjustmentGainAccountId)
            .IsRequired();

        builder.Property(x => x.InventoryAdjustmentLossAccountId)
            .IsRequired();

        builder.Property(x => x.OpeningBalanceClearingAccountId)
            .IsRequired();

        builder.Property(x => x.PurchaseReturnClearingAccountId)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId
        })
        .IsUnique();
    }
}
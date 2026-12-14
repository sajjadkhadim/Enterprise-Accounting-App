
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetImpairmentAccountsConfiguration
    : IEntityTypeConfiguration<FixedAssetImpairmentAccounts>
{
    public void Configure(EntityTypeBuilder<FixedAssetImpairmentAccounts> builder)
    {
        builder.ToTable(
            "fixed_asset_impairment_accounts",
            table =>
            {
                table.HasCheckConstraint(
                    "ck_fixed_asset_impairment_accounts_distinct_accounts",
                    """
                    impairment_loss_account_id <> accumulated_impairment_account_id
                    AND impairment_loss_account_id <> impairment_reversal_account_id
                    AND accumulated_impairment_account_id <> impairment_reversal_account_id
                    """);
            });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.ImpairmentLossAccountId)
            .IsRequired();

        builder.Property(x => x.AccumulatedImpairmentAccountId)
            .IsRequired();

        builder.Property(x => x.ImpairmentReversalAccountId)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .IsUnique()
            .HasDatabaseName("ux_fixed_asset_impairment_accounts_scope");
    }
}

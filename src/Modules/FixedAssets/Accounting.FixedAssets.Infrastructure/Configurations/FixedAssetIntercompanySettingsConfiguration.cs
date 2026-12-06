
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Domain.Organization.Entities;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetIntercompanySettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetIntercompanySettings>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetIntercompanySettings> builder)
    {
        builder.ToTable("fixed_asset_intercompany_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();
        builder.Property(x => x.DueFromAccountId).IsRequired();
        builder.Property(x => x.DueToAccountId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAtUtc).IsRequired();
        builder.Property(x => x.UpdatedAtUtc);
        
        builder.Property(x => x.Version)
            .IsRowVersion();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.DueFromAccountId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.DueToAccountId
        });

        // Company must belong to the same tenant.
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId
            })
            .HasPrincipalKey(c => new
            {
                c.TenantId,
                c.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Accounting book must belong to the selected company and tenant.
        builder.HasOne<AccountingBook>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .HasPrincipalKey(b => new
            {
                b.TenantId,
                b.CompanyId,
                b.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Due From account must belong to the same tenant.
        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.DueFromAccountId
            })
            .HasPrincipalKey(a => new
            {
                a.TenantId,
                a.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Due To account must belong to the same tenant.
        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.DueToAccountId
            })
            .HasPrincipalKey(a => new
            {
                a.TenantId,
                a.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

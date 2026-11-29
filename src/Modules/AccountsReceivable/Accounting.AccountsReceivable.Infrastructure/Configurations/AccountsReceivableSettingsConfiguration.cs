
using Accounting.AccountsReceivable.Domain.Settings.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public class AccountsReceivableSettingsConfiguration
    : IEntityTypeConfiguration<AccountsReceivableSettings>
{
    public void Configure(
        EntityTypeBuilder<AccountsReceivableSettings> builder)
    {
        builder.ToTable("accounts_receivable_settings", table =>
        {
            table.HasCheckConstraint(
                "ck_ar_settings_different_accounts",
                "output_vat_account_id IS NULL OR " +
                "receivable_control_account_id <> output_vat_account_id");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.ReceivableControlAccountId)
            .IsRequired();

        builder.Property(x => x.OutputVatAccountId);

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .IsUnique();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.ReceivableControlAccountId
            });

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.OutputVatAccountId
            });
    }
}


using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Domain.Organization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankAccountConfiguration
    : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        builder.ToTable("bank_accounts", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_accounts_opening_balance",
                "opening_balance >= 0");

            table.HasCheckConstraint(
                "ck_bank_accounts_currency_code",
                "char_length(currency_code) = 3");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Id
        });

        // Company relationship: same tenant.
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Accounting book relationship: same tenant and company.
        builder.HasOne<AccountingBook>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // General Ledger account relationship: same tenant.
        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.GeneralLedgerAccountId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.AccountName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.BankName)
            .HasMaxLength(200);

        builder.Property(x => x.BankBranch)
            .HasMaxLength(200);

        builder.Property(x => x.AccountNumber)
            .HasMaxLength(100);

        builder.Property(x => x.Iban)
            .HasMaxLength(50);

        builder.Property(x => x.SwiftCode)
            .HasMaxLength(20);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(x => x.AccountType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.OpeningBalance)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.AccountName
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.GeneralLedgerAccountId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.GeneralLedgerAccountId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.AccountingBookId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId
        });
    }
}

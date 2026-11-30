
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankStatementConfiguration
    : IEntityTypeConfiguration<BankStatement>
{
    public void Configure(EntityTypeBuilder<BankStatement> builder)
    {
        builder.ToTable("bank_statements", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_statements_period",
                "period_end_date >= period_start_date");

            table.HasCheckConstraint(
                "ck_bank_statements_statement_date",
                "statement_date >= period_start_date AND statement_date <= period_end_date");

            table.HasCheckConstraint(
                "ck_bank_statements_currency_code",
                "char_length(currency_code) = 3");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StatementNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.StatementDate)
            .IsRequired();

        builder.Property(x => x.PeriodStartDate)
            .IsRequired();

        builder.Property(x => x.PeriodEndDate)
            .IsRequired();

        builder.Property(x => x.OpeningBalance)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.ClosingBalance)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasColumnType("char(3)")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.SourceFileName)
            .HasMaxLength(255);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        // builder.Ignore(x => x.DomainEvents);

        builder.HasAlternateKey(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Id
        });

        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.BankAccountId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.BankAccountId,
            x.StatementNumber
        })
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.StatementDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BankAccountId,
            x.PeriodStartDate,
            x.PeriodEndDate
        });
    }
}

using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankStatementExceptionHistoryConfiguration
    : IEntityTypeConfiguration<BankStatementExceptionHistory>
{
    public void Configure(
        EntityTypeBuilder<BankStatementExceptionHistory> builder)
    {
        builder.ToTable("bank_statement_exception_history", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_statement_exception_history_action",
                "action IN ('Ignored', 'Reinstated')");

            table.HasCheckConstraint(
                "ck_bank_statement_exception_history_reason",
                "length(trim(reason)) > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Action)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.HasOne<BankStatementLine>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.BankStatementLineId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.BankStatementLineId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BankStatementId
        });
    }
}
using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankStatementReviewHistoryConfiguration
    : IEntityTypeConfiguration<BankStatementReviewHistory>
{
    public void Configure(
        EntityTypeBuilder<BankStatementReviewHistory> builder)
    {
        builder.ToTable("bank_statement_review_history", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_statement_review_history_action",
                "action IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "ck_bank_statement_review_history_reason_length",
                "reason IS NULL OR length(reason) <= 500");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();
        builder.Property(x => x.BankStatementId).IsRequired();

        builder.Property(x => x.Action)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.PreviousReviewerUserId);
        builder.Property(x => x.NewReviewerUserId);

        builder.Property(x => x.PerformedByUserId).IsRequired();
        builder.Property(x => x.PerformedAtUtc).IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(500);

        builder.HasOne<BankStatement>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.BankStatementId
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
            x.BankStatementId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Action,
            x.PerformedAtUtc
        });
    }
}
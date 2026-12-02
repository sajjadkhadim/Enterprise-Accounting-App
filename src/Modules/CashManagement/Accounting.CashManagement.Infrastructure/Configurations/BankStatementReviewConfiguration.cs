using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankStatementReviewConfiguration
    : IEntityTypeConfiguration<BankStatementReview>
{
    public void Configure(EntityTypeBuilder<BankStatementReview> builder)
    {
        builder.ToTable("bank_statement_reviews", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_statement_reviews_rejection_reason",
                """
                (status <> 4 AND rejection_reason IS NULL)
                OR
                (status = 4 AND rejection_reason IS NOT NULL
                    AND length(trim(rejection_reason)) > 0)
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();
        builder.Property(x => x.BankStatementId).IsRequired();

        builder.Property(x => x.AssignedReviewerUserId).IsRequired();
        builder.Property(x => x.AssignedByUserId).IsRequired();
        builder.Property(x => x.AssignedAtUtc).IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.SubmittedByUserId);
        builder.Property(x => x.SubmittedAtUtc);
        builder.Property(x => x.ReviewedByUserId);
        builder.Property(x => x.ReviewedAtUtc);

        builder.Property(x => x.RejectionReason)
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
            x.BankStatementId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status,
            x.AssignedReviewerUserId
        });
    }
}
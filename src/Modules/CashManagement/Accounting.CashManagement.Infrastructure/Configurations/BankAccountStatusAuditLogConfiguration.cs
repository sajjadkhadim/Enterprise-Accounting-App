
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankAccountStatusAuditLogConfiguration
    : IEntityTypeConfiguration<BankAccountStatusAuditLog>
{
    public void Configure(EntityTypeBuilder<BankAccountStatusAuditLog> builder)
    {
        builder.ToTable("bank_account_status_audit_logs", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_account_status_audit_previous_status",
                "previous_status > 0");

            table.HasCheckConstraint(
                "ck_bank_account_status_audit_new_status",
                "new_status > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PreviousStatus)
            .IsRequired();

        builder.Property(x => x.NewStatus)
            .IsRequired();

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.Property(x => x.Comments)
            .HasMaxLength(1000);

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
            x.BankAccountId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PerformedByUserId
        });
    }
}

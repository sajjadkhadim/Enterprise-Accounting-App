using Accounting.Domain.GeneralLedger.Entities;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.GeneralLedger.Infrastructure.Persistence.Configurations;

public sealed class JournalNumberSequenceConfiguration
    : IEntityTypeConfiguration<JournalNumberSequence>
{
    public void Configure(
        EntityTypeBuilder<JournalNumberSequence> builder)
    {
        builder.ToTable("journal_number_sequences", table =>
        {
            table.HasCheckConstraint(
                "ck_journal_number_sequences_month",
                "\"month\" >= 1 AND \"month\" <= 12");

            table.HasCheckConstraint(
                "ck_journal_number_sequences_last_number",
                "\"last_number\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.TenantId,
            x.AccountingBookId,
            x.Year,
            x.Month
        });

        builder.Property(x => x.Year)
            .IsRequired();

        builder.Property(x => x.Month)
            .IsRequired();

        builder.Property(x => x.LastNumber)
            .IsRequired();

        builder.HasOne<AccountingBook>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.AccountingBookId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
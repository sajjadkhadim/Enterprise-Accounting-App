
using Accounting.FixedAssets.Domain.Leases.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class LeaseLiabilityTransactionConfiguration
    : IEntityTypeConfiguration<LeaseLiabilityTransaction>
{
    public void Configure(EntityTypeBuilder<LeaseLiabilityTransaction> builder)
    {
        builder.ToTable("lease_liability_transactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransactionType).HasConversion<int>();

        builder.Property(x => x.Amount).HasPrecision(19, 4);
        builder.Property(x => x.LiabilityBefore).HasPrecision(19, 4);
        builder.Property(x => x.LiabilityAfter).HasPrecision(19, 4);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.LeaseId,
            x.TransactionDate
        });

        builder.HasIndex(x => x.JournalEntryId);
    }
}

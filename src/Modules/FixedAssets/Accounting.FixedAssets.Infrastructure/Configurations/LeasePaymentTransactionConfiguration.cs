
using Accounting.FixedAssets.Domain.Leases.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class LeasePaymentTransactionConfiguration
    : IEntityTypeConfiguration<LeasePaymentTransaction>
{
    public void Configure(EntityTypeBuilder<LeasePaymentTransaction> builder)
    {
        builder.ToTable("lease_payment_transactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.PaymentReference)
            .HasMaxLength(200);

        builder.Property(x => x.PaymentDate)
            .IsRequired();

        builder.Property(x => x.CashAccountId)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne<LeasePaymentSchedule>()
            .WithMany()
            .HasForeignKey(x => x.PaymentScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.LeaseId,
            x.PaymentDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.PaymentScheduleId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CashAccountId
        });
    }
}

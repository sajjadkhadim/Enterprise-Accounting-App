
using Accounting.FixedAssets.Domain.Leases.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class LeasePaymentScheduleConfiguration
    : IEntityTypeConfiguration<LeasePaymentSchedule>
{
    public void Configure(EntityTypeBuilder<LeasePaymentSchedule> builder)
    {
        builder.ToTable("lease_payment_schedules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.OpeningLiability).HasPrecision(19, 4);
        builder.Property(x => x.PaymentAmount).HasPrecision(19, 4);
        builder.Property(x => x.InterestExpense).HasPrecision(19, 4);
        builder.Property(x => x.PrincipalPayment).HasPrecision(19, 4);
        builder.Property(x => x.ClosingLiability).HasPrecision(19, 4);
        builder.Property(x => x.AmountPaid).HasPrecision(19, 4);

        builder.Property(x => x.Status).HasConversion<int>();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.LeaseId,
            x.PeriodNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.DueDate,
            x.Status
        });
    }
}

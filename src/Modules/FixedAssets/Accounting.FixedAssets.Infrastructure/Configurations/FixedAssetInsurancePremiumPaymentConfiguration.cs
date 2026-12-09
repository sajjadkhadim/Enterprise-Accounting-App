
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsurancePremiumPaymentConfiguration
    : IEntityTypeConfiguration<FixedAssetInsurancePremiumPayment>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsurancePremiumPayment> builder)
    {
        builder.ToTable("fixed_asset_insurance_premium_payments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PaymentDate)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.PaymentReference)
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InsurancePolicyId,
            x.PaymentDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.JournalEntryId
        })
        .IsUnique()
        .HasFilter("journal_entry_id IS NOT NULL");

        builder.HasOne<FixedAssetInsurancePolicy>()
            .WithMany()
            .HasForeignKey(x => x.InsurancePolicyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

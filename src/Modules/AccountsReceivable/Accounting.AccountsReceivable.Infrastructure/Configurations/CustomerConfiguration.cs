
using Accounting.AccountsReceivable.Domain.Customers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public sealed class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers", table =>
        {
            table.HasCheckConstraint(
                "ck_customers_country_code",
                "length(country_code) = 2");

            table.HasCheckConstraint(
                "ck_customers_currency_code",
                "length(currency_code) = 3");

            table.HasCheckConstraint(
                "ck_customers_payment_terms_days",
                "payment_terms_days >= 0");

            table.HasCheckConstraint(
                "ck_customers_credit_limit",
                "credit_limit >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomerCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.LegalName)
            .HasMaxLength(250);

        builder.Property(x => x.TaxRegistrationNumber)
            .HasMaxLength(100);

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.Phone)
            .HasMaxLength(50);

        builder.Property(x => x.Address)
            .HasMaxLength(1000);

        builder.Property(x => x.CountryCode)
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.PaymentTermsDays)
            .IsRequired();

        builder.Property(x => x.CreditLimit)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CustomerCode
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.Name
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.Status
        });
    }
}

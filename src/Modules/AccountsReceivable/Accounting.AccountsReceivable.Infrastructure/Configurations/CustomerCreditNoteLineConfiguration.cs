using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public class CustomerCreditNoteLineConfiguration
    : IEntityTypeConfiguration<CustomerCreditNoteLine>
{
    public void Configure(EntityTypeBuilder<CustomerCreditNoteLine> builder)
    {
        builder.ToTable("customer_credit_note_lines", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_credit_note_lines_quantity",
                "quantity > 0");

            table.HasCheckConstraint(
                "ck_customer_credit_note_lines_unit_price",
                "unit_price > 0");

            table.HasCheckConstraint(
                "ck_customer_credit_note_lines_tax_rate",
                "tax_rate >= 0 AND tax_rate <= 100");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomerCreditNoteId)
            .IsRequired();

        builder.Property(x => x.AccountId)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(x => x.TaxRate)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TaxAmount);
        builder.Ignore(x => x.Total);

        builder.HasIndex(x => x.CustomerCreditNoteId);

        builder.HasIndex(x => x.AccountId);
    }
}

using Accounting.AccountsPayable.Domain.Bills.Entities;
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsPayable.Infrastructure.CreditNotes.Configurations;

public sealed class SupplierCreditNoteApplicationConfiguration
    : IEntityTypeConfiguration<SupplierCreditNoteApplication>
{
    public void Configure(
        EntityTypeBuilder<SupplierCreditNoteApplication> builder)
    {
        builder.ToTable("supplier_credit_note_applications", table =>
        {
            table.HasCheckConstraint(
                "ck_supplier_credit_note_applications_amount",
                "amount > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(x => x.AppliedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.SupplierCreditNoteId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.SupplierBillId
        });

        builder.HasOne<SupplierCreditNote>()
            .WithMany()
            .HasForeignKey(x => x.SupplierCreditNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SupplierBill>()
            .WithMany()
            .HasForeignKey(x => x.SupplierBillId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

using Accounting.AccountsPayable.Domain.Payments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsPayable.Infrastructure.Payments.Configurations;

public class SupplierPaymentAllocationConfiguration
    : IEntityTypeConfiguration<SupplierPaymentAllocation>
{
    public void Configure(
        EntityTypeBuilder<SupplierPaymentAllocation> builder)
    {
        builder.ToTable("supplier_payment_allocations", table =>
        {
            table.HasCheckConstraint(
                "ck_supplier_payment_allocations_amount",
                "amount > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property<Guid>("SupplierPaymentId")
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.HasIndex("SupplierPaymentId", nameof(SupplierPaymentAllocation.SupplierBillId))
            .IsUnique();

        builder.HasIndex(x => x.SupplierBillId);

        builder.HasOne<
                Accounting.AccountsPayable.Domain.Bills.Entities.SupplierBill>()
            .WithMany()
            .HasForeignKey(x => x.SupplierBillId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
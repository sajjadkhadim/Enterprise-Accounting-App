
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public sealed class CustomerReceiptAllocationConfiguration
    : IEntityTypeConfiguration<CustomerReceiptAllocation>
{
    public void Configure(
        EntityTypeBuilder<CustomerReceiptAllocation> builder)
    {
        builder.ToTable("customer_receipt_allocations", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_receipt_allocations_amount",
                "amount > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomerReceiptId)
            .IsRequired();

        builder.Property(x => x.CustomerInvoiceId)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.CustomerReceiptId,
            x.CustomerInvoiceId
        }).IsUnique();

        builder.HasIndex(x => x.CustomerInvoiceId);
    }
}

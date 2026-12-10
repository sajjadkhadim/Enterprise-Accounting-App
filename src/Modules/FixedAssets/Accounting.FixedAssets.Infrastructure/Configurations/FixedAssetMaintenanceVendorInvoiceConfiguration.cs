
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceVendorInvoiceConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceVendorInvoice>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetMaintenanceVendorInvoice> builder)
    {
        builder.ToTable("fixed_asset_maintenance_vendor_invoices");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InvoiceNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.PaidAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.Property(x => x.InvoiceDate)
            .IsRequired();

        builder.Property(x => x.DueDate);

        builder.Property(x => x.ApprovalStatus)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.SubmittedByUserId);
        builder.Property(x => x.SubmittedAtUtc);

        builder.Property(x => x.ApprovedByUserId);
        builder.Property(x => x.ApprovedAtUtc);

        builder.Property(x => x.RejectedByUserId);
        builder.Property(x => x.RejectedAtUtc);

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasOne<FixedAssetMaintenanceVendor>()
            .WithMany()
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FixedAssetMaintenanceWorkOrder>()
            .WithMany()
            .HasForeignKey(x => x.WorkOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InvoiceNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.VendorId,
            x.InvoiceDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.WorkOrderId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.ApprovalStatus,
            x.InvoiceDate
        });
    }
}

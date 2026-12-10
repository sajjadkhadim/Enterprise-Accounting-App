using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceVendorInvoiceApprovalHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceVendorInvoiceApprovalHistory>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetMaintenanceVendorInvoiceApprovalHistory> builder)
    {
        builder.ToTable("fixed_asset_maintenance_vendor_invoice_approval_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.ActionByUserId)
            .IsRequired();

        builder.Property(x => x.ActionAtUtc)
            .IsRequired();

        builder.Property(x => x.Comments)
            .HasMaxLength(2000);

        builder.HasOne<FixedAssetMaintenanceVendorInvoice>()
            .WithMany()
            .HasForeignKey(x => x.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InvoiceId,
            x.ActionAtUtc
        });
    }
}
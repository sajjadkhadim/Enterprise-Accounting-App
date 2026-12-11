using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceVendorInvoiceEmailHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceVendorInvoiceEmailHistory>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetMaintenanceVendorInvoiceEmailHistory> builder)
    {
        builder.ToTable("fixed_asset_maintenance_vendor_invoice_email_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();
        builder.Property(x => x.InvoiceId).IsRequired();

        builder.Property(x => x.RecipientEmail)
            .HasMaxLength(320)
            .IsRequired();

        builder.Property(x => x.Subject)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.SentByUserId).IsRequired();
        builder.Property(x => x.SentAtUtc).IsRequired();
        builder.Property(x => x.IsSuccessful).IsRequired();

        builder.Property(x => x.ErrorMessage)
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
            x.SentAtUtc
        });
    }
}
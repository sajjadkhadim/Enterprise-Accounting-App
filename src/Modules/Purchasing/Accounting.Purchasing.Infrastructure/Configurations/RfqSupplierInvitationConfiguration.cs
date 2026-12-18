
using Accounting.Purchasing.Domain.Rfqs.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class RfqSupplierInvitationConfiguration
    : IEntityTypeConfiguration<RfqSupplierInvitation>
{
    public void Configure(EntityTypeBuilder<RfqSupplierInvitation> builder)
    {
        builder.ToTable("rfq_supplier_invitations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.RequestForQuotationId)
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.InvitedAtUtc)
            .IsRequired();

        builder.Property(x => x.ResponseNotes)
            .HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.RequestForQuotationId,
            x.SupplierId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SupplierId
        });
    }
}

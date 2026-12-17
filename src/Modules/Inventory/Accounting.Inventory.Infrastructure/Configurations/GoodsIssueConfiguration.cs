
using Accounting.Inventory.Domain.GoodsIssues.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public class GoodsIssueConfiguration : IEntityTypeConfiguration<GoodsIssue>
{
    public void Configure(EntityTypeBuilder<GoodsIssue> builder)
    {
        builder.ToTable("goods_issues");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.IssueNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.IssueDateUtc)
            .IsRequired();

        builder.Property(x => x.IssueReason)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.PostedAtUtc);

        builder.Property(x => x.PostedByUserId);

        builder.Property(x => x.JournalEntryId)
            .IsRequired(false);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.GoodsIssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.IssueNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.WarehouseId,
            x.IssueDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.JournalEntryId
        });
    }
}

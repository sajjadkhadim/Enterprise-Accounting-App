
using Accounting.Inventory.Domain.Valuation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryCostingPolicyConfiguration
    : IEntityTypeConfiguration<InventoryCostingPolicy>
{
    public void Configure(EntityTypeBuilder<InventoryCostingPolicy> builder)
    {
        builder.ToTable("inventory_costing_policies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.CostingMethod)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId
        })
        .IsUnique();
    }
}


using Accounting.Infrastructure.Persistence.Configurations;
using Accounting.Inventory.Domain.PurchaseReturns.Entities;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryModelConfiguration : IAppDbContextModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        // Explicitly register Purchase Return entities.
        modelBuilder.Entity<PurchaseReturn>();
        modelBuilder.Entity<PurchaseReturnLine>();

        // Apply all Inventory EF configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(InventoryModelConfiguration).Assembly);
    }
}

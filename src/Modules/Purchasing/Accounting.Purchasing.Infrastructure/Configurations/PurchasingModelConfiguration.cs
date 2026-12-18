
using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class PurchasingModelConfiguration : IAppDbContextModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PurchasingModelConfiguration).Assembly);
    }
}

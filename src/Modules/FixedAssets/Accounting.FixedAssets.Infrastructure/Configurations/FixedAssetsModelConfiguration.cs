using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetsModelConfiguration
    : IAppDbContextModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(FixedAssetsModelConfiguration).Assembly);
    }
}
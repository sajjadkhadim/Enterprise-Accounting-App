using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class CashManagementModelConfiguration
    : IAppDbContextModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CashManagementModelConfiguration).Assembly);
    }
}
using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Notifications.Infrastructure.Configurations;

public sealed class NotificationsModelConfiguration
    : IAppDbContextModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(NotificationsModelConfiguration).Assembly);
    }
}
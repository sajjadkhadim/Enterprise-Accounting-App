using Accounting.Infrastructure.Persistence.Configurations;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Application.Services;
using Accounting.Notifications.Domain.Interfaces;
using Accounting.Notifications.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Notifications.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();

        services.AddScoped<IAppDbContextModelConfiguration, Configurations.NotificationsModelConfiguration>();

        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationPreferenceService, NotificationPreferenceService>();
        
        return services;
    }
}

using Accounting.Infrastructure.Persistence.Configurations;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using Accounting.Inventory.Infrastructure.Configurations;
using Accounting.Inventory.Infrastructure.Item.Repositories;
using Accounting.Inventory.Infrastructure.Warehouse.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAppDbContextModelConfiguration, InventoryModelConfiguration>();

        services.AddScoped<IInventoryItemRepository, InventoryItemRepository>();
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<IWarehouseLocationRepository, WarehouseLocationRepository>();

        return services;
    }
}

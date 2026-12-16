using Accounting.Inventory.Application.Item.Interfaces;
using Accounting.Inventory.Application.Item.Services;
using Accounting.Inventory.Application.Warehouse.Interfaces;
using Accounting.Inventory.Application.Warehouse.Services;
using Microsoft.Extensions.DependencyInjection;


namespace Accounting.Inventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryApplication(this IServiceCollection services)
    {

        services.AddScoped<IInventoryItemService, InventoryItemService>();
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<IWarehouseLocationService, WarehouseLocationService>();

        return services;

    }

}

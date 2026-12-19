
using Accounting.Infrastructure.Persistence.Configurations;
using Accounting.Inventory.Domain.Accounting.Interfaces;
using Accounting.Inventory.Domain.Adjustments.Interfaces;
using Accounting.Inventory.Domain.GoodsIssues.Interfaces;
using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Inventory.Domain.OpeningBalances.Interfaces;
using Accounting.Inventory.Domain.PurchaseReturns.Interfaces;
using Accounting.Inventory.Domain.StockLedger.Interfaces;
using Accounting.Inventory.Domain.StockTransfers.Interfaces;
using Accounting.Inventory.Domain.Valuation.Interfaces;
using Accounting.Inventory.Domain.Warehouse.Interfaces;
using Accounting.Inventory.Infrastructure.Accounting.Repositories;
using Accounting.Inventory.Infrastructure.Adjustments.Repositories;
using Accounting.Inventory.Infrastructure.Configurations;
using Accounting.Inventory.Infrastructure.GoodsIssues.Repositories;
using Accounting.Inventory.Infrastructure.GoodsReceipts.Repositories;
using Accounting.Inventory.Infrastructure.Item.Repositories;
using Accounting.Inventory.Infrastructure.OpeningBalances.Repositories;
using Accounting.Inventory.Infrastructure.PurchaseReturns.Repositories;
using Accounting.Inventory.Infrastructure.StockLedger.Repositories;
using Accounting.Inventory.Infrastructure.StockTransfers.Repositories;
using Accounting.Inventory.Infrastructure.Valuation.Repositories;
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
        services.AddScoped<IInventoryOpeningBalanceRepository, InventoryOpeningBalanceRepository>();
        services.AddScoped<IGoodsReceiptRepository, GoodsReceiptRepository>();
        services.AddScoped<IGoodsIssueRepository, GoodsIssueRepository>();
        services.AddScoped<IInventoryStockLedgerRepository, InventoryStockLedgerRepository>();
        services.AddScoped<IInventoryStockTransferRepository, InventoryStockTransferRepository>();
        services.AddScoped<IInventoryAdjustmentRepository, InventoryAdjustmentRepository>();
        services.AddScoped<IInventoryValuationRepository, InventoryValuationRepository>();
        services.AddScoped<IInventoryGlAccountMappingRepository, InventoryGlAccountMappingRepository>();
        services.AddScoped<IInventoryAccountingBookRepository, InventoryAccountingBookRepository>();
        services.AddScoped<IInventoryCostingPolicyRepository, InventoryCostingPolicyRepository>();
        services.AddScoped<IPurchaseReturnRepository, PurchaseReturnRepository>();

        return services;
    }
}

using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Application.Accounting.Services;
using Accounting.Inventory.Application.Adjustments.Interfaces;
using Accounting.Inventory.Application.Adjustments.Services;
using Accounting.Inventory.Application.GoodsIssues.Interfaces;
using Accounting.Inventory.Application.GoodsIssues.Services;
using Accounting.Inventory.Application.GoodsReceipts.Interfaces;
using Accounting.Inventory.Application.GoodsReceipts.Services;
using Accounting.Inventory.Application.Item.Interfaces;
using Accounting.Inventory.Application.Item.Services;
using Accounting.Inventory.Application.OpeningBalances.Interfaces;
using Accounting.Inventory.Application.OpeningBalances.Services;
using Accounting.Inventory.Application.PurchaseReturns.Interfaces;
using Accounting.Inventory.Application.PurchaseReturns.Services;
using Accounting.Inventory.Application.StockLedger.Interfaces;
using Accounting.Inventory.Application.StockLedger.Services;
using Accounting.Inventory.Application.StockTransfers.Interfaces;
using Accounting.Inventory.Application.StockTransfers.Services;
using Accounting.Inventory.Application.Valuation.Interfaces;
using Accounting.Inventory.Application.Valuation.Services;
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
        services.AddScoped<IInventoryOpeningBalanceService, InventoryOpeningBalanceService>();
        services.AddScoped<IGoodsReceiptService, GoodsReceiptService>();
        services.AddScoped<IGoodsIssueService, GoodsIssueService>();
        services.AddScoped<IInventoryStockLedgerService, InventoryStockLedgerService>();
        services.AddScoped<IStockLedgerBackfillService, StockLedgerBackfillService>();
        services.AddScoped<IInventoryStockTransferService, InventoryStockTransferService>();
        services.AddScoped<IInventoryAdjustmentService, InventoryAdjustmentService>();
        services.AddScoped<IInventoryValuationService, InventoryValuationService>();
        services.AddScoped<IInventoryGlAccountMappingService, InventoryGlAccountMappingService>();
        services.AddScoped<IInventoryJournalService, InventoryJournalService>();
        services.AddScoped<IInventoryCostingPolicyService, InventoryCostingPolicyService>();
        services.AddScoped<IGoodsIssueCostingService, GoodsIssueCostingService>();
        // Purchase Returns
        services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();

        return services;

    }

}

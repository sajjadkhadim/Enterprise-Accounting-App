
using Accounting.Inventory.Application.GoodsIssues.DTOs;

namespace Accounting.Inventory.Application.GoodsIssues.Interfaces;

public interface IGoodsIssueCostingService
{
    Task<GoodsIssueCostResult> CalculateCostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid inventoryItemId,
        Guid warehouseId,
        Guid? warehouseLocationId,
        DateTime transactionDateUtc,
        decimal issuedQuantity,
        string currencyCode,
        CancellationToken cancellationToken = default);
}

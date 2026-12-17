using Accounting.Inventory.Application.StockLedger.DTOs;

namespace Accounting.Inventory.Application.StockLedger.Interfaces;

public interface IStockLedgerBackfillService
{
    Task<StockLedgerBackfillResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);
}
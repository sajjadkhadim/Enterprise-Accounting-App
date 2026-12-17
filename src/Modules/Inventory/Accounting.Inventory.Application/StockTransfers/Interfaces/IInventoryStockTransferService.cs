
using Accounting.Inventory.Application.StockTransfers.DTOs;

namespace Accounting.Inventory.Application.StockTransfers.Interfaces;

public interface IInventoryStockTransferService
{
    Task<InventoryStockTransferResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateInventoryStockTransferRequest request,
        CancellationToken cancellationToken = default);

    Task<InventoryStockTransferResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid transferId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryStockTransferResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<InventoryStockTransferResponse> PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid transferId,
        Guid userId,
        CancellationToken cancellationToken = default);
}

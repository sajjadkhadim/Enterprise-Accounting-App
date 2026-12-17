using Accounting.Inventory.Application.GoodsReceipts.DTOs;

namespace Accounting.Inventory.Application.GoodsReceipts.Interfaces;

public interface IGoodsReceiptService
{
    Task<GoodsReceiptResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateGoodsReceiptRequest request,
        CancellationToken cancellationToken = default);

    Task<GoodsReceiptResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid receiptId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GoodsReceiptResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid receiptId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
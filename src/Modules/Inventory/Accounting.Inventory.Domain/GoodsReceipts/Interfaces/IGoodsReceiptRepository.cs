using Accounting.Inventory.Domain.GoodsReceipts.Entities;

namespace Accounting.Inventory.Domain.GoodsReceipts.Interfaces;

public interface IGoodsReceiptRepository
{
    Task<GoodsReceipt?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid receiptId,
        CancellationToken cancellationToken = default);

    Task<GoodsReceipt?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string receiptNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        GoodsReceipt receipt,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
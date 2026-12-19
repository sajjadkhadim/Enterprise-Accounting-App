using Accounting.Inventory.Domain.PurchaseReturns.Entities;

namespace Accounting.Inventory.Domain.PurchaseReturns.Interfaces;

public interface IPurchaseReturnRepository
{
    Task<PurchaseReturn?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseReturnId,
        CancellationToken cancellationToken = default);

    Task<PurchaseReturn?> GetByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string returnNumber,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PurchaseReturn>> GetByGoodsReceiptAsync(
        Guid tenantId,
        Guid companyId,
        Guid goodsReceiptId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PurchaseReturn>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        PurchaseReturn purchaseReturn,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

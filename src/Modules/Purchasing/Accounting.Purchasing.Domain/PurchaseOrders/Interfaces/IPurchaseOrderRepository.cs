using Accounting.Purchasing.Domain.PurchaseOrders.Entities;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;

namespace Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;

public interface IPurchaseOrderRepository
{
    Task<PurchaseOrder?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<PurchaseOrder> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId,
        PurchaseOrderStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string purchaseOrderNumber,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        PurchaseOrder purchaseOrder,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
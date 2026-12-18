using Accounting.Purchasing.Application.PurchaseOrders.DTOs;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;

namespace Accounting.Purchasing.Application.PurchaseOrders.Interfaces;

public interface IPurchaseOrderService
{
    Task<PurchaseOrderResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreatePurchaseOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderListResponse> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId,
        PurchaseOrderStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        Guid approvedByUserId,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderResponse> MarkSentToSupplierAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);

    Task<PurchaseOrderResponse> CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default);
}
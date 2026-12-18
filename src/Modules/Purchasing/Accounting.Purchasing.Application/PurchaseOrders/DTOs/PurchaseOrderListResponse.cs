namespace Accounting.Purchasing.Application.PurchaseOrders.DTOs;

public sealed record PurchaseOrderListResponse(
    IReadOnlyList<PurchaseOrderResponse> Items,
    int TotalCount,
    int Page,
    int PageSize);
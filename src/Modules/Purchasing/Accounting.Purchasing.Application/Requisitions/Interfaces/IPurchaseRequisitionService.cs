
using Accounting.Purchasing.Application.Requisitions.DTOs;
using Accounting.Purchasing.Domain.Requisitions.Enums;

namespace Accounting.Purchasing.Application.Requisitions.Interfaces;

public interface IPurchaseRequisitionService
{
    Task<PurchaseRequisitionResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CreatePurchaseRequisitionRequest request,
        CancellationToken cancellationToken = default);

    Task<PurchaseRequisitionResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<PurchaseRequisitionResponse> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? search,
        PurchaseRequisitionStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PurchaseRequisitionResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default);

    Task<PurchaseRequisitionResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        Guid approverUserId,
        CancellationToken cancellationToken = default);

    Task<PurchaseRequisitionResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default);

    Task CancelAsync(
            Guid tenantId,
            Guid companyId,
            Guid requisitionId,
            CancellationToken cancellationToken = default);
}

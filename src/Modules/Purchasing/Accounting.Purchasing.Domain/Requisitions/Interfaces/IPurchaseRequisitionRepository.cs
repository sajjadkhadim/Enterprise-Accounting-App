
using Accounting.Purchasing.Domain.Requisitions.Entities;
using Accounting.Purchasing.Domain.Requisitions.Enums;

namespace Accounting.Purchasing.Domain.Requisitions.Interfaces;

public interface IPurchaseRequisitionRepository
{
    Task<PurchaseRequisition?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<PurchaseRequisition> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? search,
        PurchaseRequisitionStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        PurchaseRequisition requisition,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        string requisitionNumber,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

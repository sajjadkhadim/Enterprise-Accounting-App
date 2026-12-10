
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceWorkOrderRepository
{
    Task<FixedAssetMaintenanceWorkOrder?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken);

    Task<FixedAssetMaintenanceWorkOrder?> GetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetByStatusAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        MaintenanceStatus status,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetByDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken);

    Task<bool> ExistsByWorkOrderNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string workOrderNumber,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FixedAssetMaintenanceWorkOrder>> GetOverdueCandidatesAsync(
        DateOnly currentDate,
        CancellationToken cancellationToken = default);
        
    Task AddAsync(
        FixedAssetMaintenanceWorkOrder workOrder,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}

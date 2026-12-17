
using Accounting.Inventory.Application.Adjustments.DTOs;

namespace Accounting.Inventory.Application.Adjustments.Interfaces;

public interface IInventoryAdjustmentService
{
    Task<InventoryAdjustmentResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateInventoryAdjustmentRequest request,
        CancellationToken cancellationToken = default);

    Task<InventoryAdjustmentResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid adjustmentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryAdjustmentResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<InventoryAdjustmentResponse> PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid adjustmentId,
        Guid userId,
        CancellationToken cancellationToken = default);
}

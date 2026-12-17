
using Accounting.Inventory.Application.Valuation.DTOs;

namespace Accounting.Inventory.Application.Valuation.Interfaces;

public interface IInventoryValuationService
{
    Task<InventoryValuationResponse> CalculateAsync(
        Guid tenantId,
        Guid companyId,
        CalculateInventoryValuationRequest request,
        CancellationToken cancellationToken = default);

    Task<InventoryValuationResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid valuationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryValuationResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default);
}

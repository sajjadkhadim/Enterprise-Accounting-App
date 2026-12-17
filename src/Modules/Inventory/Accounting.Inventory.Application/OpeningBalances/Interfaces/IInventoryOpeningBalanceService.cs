
using Accounting.Inventory.Application.OpeningBalances.DTOs;

namespace Accounting.Inventory.Application.OpeningBalances.Interfaces;

public interface IInventoryOpeningBalanceService
{
    Task<InventoryOpeningBalanceResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        string referenceNumber,
        DateTime openingDateUtc,
        decimal openingQuantity,
        decimal unitCost,
        string currencyCode = "AED",
        Guid? warehouseLocationId = null,
        CancellationToken cancellationToken = default);

    Task<InventoryOpeningBalanceResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid openingBalanceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryOpeningBalanceResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid openingBalanceId,
        Guid userId,
        CancellationToken cancellationToken = default);
}

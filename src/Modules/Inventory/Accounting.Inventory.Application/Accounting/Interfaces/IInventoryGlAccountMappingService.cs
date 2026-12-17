using Accounting.Inventory.Application.Accounting.DTOs;

namespace Accounting.Inventory.Application.Accounting.Interfaces;

public interface IInventoryGlAccountMappingService
{
    Task<InventoryGlAccountMappingResponse> SaveAsync(
        Guid tenantId,
        Guid companyId,
        SaveInventoryGlAccountMappingRequest request,
        CancellationToken cancellationToken = default);

    Task<InventoryGlAccountMappingResponse?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);
}
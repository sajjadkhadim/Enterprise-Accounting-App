using Accounting.Inventory.Application.PurchaseReturns.DTOs;

namespace Accounting.Inventory.Application.PurchaseReturns.Interfaces;

public interface IPurchaseReturnService
{
    Task<PurchaseReturnResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreatePurchaseReturnRequest request,
        CancellationToken cancellationToken = default);

    Task<PurchaseReturnResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseReturnId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PurchaseReturnResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task PostAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid purchaseReturnId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipProjectBudgetService
{
    Task<FixedAssetCipProjectBudgetResponse> SetBudgetAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid projectId,
        decimal approvedBudget,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipProjectBudgetResponse> GetBudgetAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);
}
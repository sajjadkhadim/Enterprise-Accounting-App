using Accounting.FixedAssets.Application.Budgets.DTOs;

namespace Accounting.FixedAssets.Application.Budgets.Interfaces;

public interface IFixedAssetBudgetVarianceRepository
{
    Task<FixedAssetBudgetVarianceResponse> GetVarianceAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetBudgetVarianceQuery query,
        CancellationToken cancellationToken = default);
}
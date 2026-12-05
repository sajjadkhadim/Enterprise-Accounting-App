using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class GetFixedAssetBudgetVarianceService
{
    private readonly IFixedAssetBudgetVarianceRepository _repository;

    public GetFixedAssetBudgetVarianceService(
        IFixedAssetBudgetVarianceRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetBudgetVarianceResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetBudgetVarianceQuery query,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company and accounting book IDs are required.");
        }

        ArgumentNullException.ThrowIfNull(query);

        return await _repository.GetVarianceAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}

using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class ApproveFixedAssetBudgetService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public ApproveFixedAssetBudgetService(
        IFixedAssetBudgetRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid approvedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            budgetId == Guid.Empty ||
            approvedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "All identifiers are required.");
        }

        await _repository.ApproveAsync(
            tenantId,
            companyId,
            accountingBookId,
            budgetId,
            approvedByUserId,
            cancellationToken);
    }
}

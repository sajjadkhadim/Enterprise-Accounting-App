
using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class CancelFixedAssetBudgetService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public CancelFixedAssetBudgetService(
        IFixedAssetBudgetRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            budgetId == Guid.Empty)
        {
            throw new ArgumentException(
                "All budget identifiers are required.");
        }

        await _repository.CancelAsync(
            tenantId,
            companyId,
            accountingBookId,
            budgetId,
            cancellationToken);
    }
}

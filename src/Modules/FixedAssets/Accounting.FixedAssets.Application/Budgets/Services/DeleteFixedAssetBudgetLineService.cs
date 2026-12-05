
using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class DeleteFixedAssetBudgetLineService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public DeleteFixedAssetBudgetLineService(
        IFixedAssetBudgetRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            budgetId == Guid.Empty ||
            lineId == Guid.Empty)
        {
            throw new ArgumentException(
                "All budget identifiers are required.");
        }

        await _repository.DeleteLineAsync(
            tenantId,
            companyId,
            accountingBookId,
            budgetId,
            lineId,
            cancellationToken);
    }
}

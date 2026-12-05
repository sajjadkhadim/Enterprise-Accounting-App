
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class UpdateFixedAssetBudgetLineService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public UpdateFixedAssetBudgetLineService(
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
        UpdateFixedAssetBudgetLineRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            budgetId == Guid.Empty ||
            lineId == Guid.Empty)
        {
            throw new ArgumentException(
                "All budget and line identifiers are required.");
        }

        ArgumentNullException.ThrowIfNull(request);

        var budget = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            budgetId,
            cancellationToken);

        if (budget is null)
            throw new KeyNotFoundException(
                "Fixed asset budget was not found.");

        if (request.ExpectedAcquisitionDate < budget.StartDate ||
            request.ExpectedAcquisitionDate > budget.EndDate)
        {
            throw new ArgumentException(
                "Expected acquisition date must fall within the budget period.");
        }

        await _repository.UpdateLineAsync(
            tenantId,
            companyId,
            accountingBookId,
            budgetId,
            lineId,
            request.CategoryId,
            request.Description,
            request.ExpectedAcquisitionDate,
            request.PlannedQuantity,
            request.UnitBudgetAmount,
            cancellationToken);
    }
}

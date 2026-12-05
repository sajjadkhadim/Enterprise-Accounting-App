
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;
using Accounting.FixedAssets.Domain.Budgets.Entities;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class AddFixedAssetBudgetLineService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public AddFixedAssetBudgetLineService(
        IFixedAssetBudgetRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        AddFixedAssetBudgetLineRequest request,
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

        var line = new FixedAssetBudgetLine(
            tenantId,
            budgetId,
            request.CategoryId,
            request.Description,
            request.ExpectedAcquisitionDate,
            request.PlannedQuantity,
            request.UnitBudgetAmount);

        await _repository.AddLineAsync(
            tenantId,
            companyId,
            accountingBookId,
            line,
            cancellationToken);
    }
}

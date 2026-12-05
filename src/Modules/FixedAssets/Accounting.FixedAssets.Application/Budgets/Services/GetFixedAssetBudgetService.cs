
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class GetFixedAssetBudgetService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public GetFixedAssetBudgetService(
        IFixedAssetBudgetRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetBudgetResponse?> ExecuteAsync(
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
                "Tenant, company, accounting book and budget IDs are required.");
        }

        var budget = await _repository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            budgetId,
            cancellationToken);

        if (budget is null)
            return null;

        var lines = await _repository.GetLinesAsync(
            tenantId,
            budgetId,
            cancellationToken);

        var lineResponses = lines.Select(x =>
            new FixedAssetBudgetLineResponse(
                x.Id,
                x.CategoryId,
                x.Description,
                x.ExpectedAcquisitionDate,
                x.PlannedQuantity,
                x.UnitBudgetAmount,
                x.TotalBudgetAmount))
            .ToList();

        return new FixedAssetBudgetResponse(
            budget.Id,
            budget.BudgetCode,
            budget.Name,
            budget.Description,
            budget.FiscalYear,
            budget.StartDate,
            budget.EndDate,
            budget.CurrencyCode,
            budget.TotalBudgetAmount,
            budget.Status,
            budget.CreatedByUserId,
            budget.CreatedAtUtc,
            budget.ApprovedByUserId,
            budget.ApprovedAtUtc,
            lineResponses);
    }
}

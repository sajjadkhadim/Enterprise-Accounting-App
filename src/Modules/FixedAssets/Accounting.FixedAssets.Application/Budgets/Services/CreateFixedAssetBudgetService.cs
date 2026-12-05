
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;
using Accounting.FixedAssets.Domain.Budgets.Entities;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class CreateFixedAssetBudgetService
{
    private readonly IFixedAssetBudgetRepository _repository;

    public CreateFixedAssetBudgetService(
        IFixedAssetBudgetRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetBudgetResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetBudgetRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book and user IDs are required.");
        }

        if (request.Lines is null || request.Lines.Count == 0)
        {
            throw new ArgumentException(
                "At least one budget line is required.");
        }

        if (request.StartDate > request.EndDate)
        {
            throw new ArgumentException(
                "Budget start date cannot be later than its end date.");
        }

        foreach (var line in request.Lines)
        {
            ArgumentNullException.ThrowIfNull(line);

            if (line.ExpectedAcquisitionDate < request.StartDate ||
                line.ExpectedAcquisitionDate > request.EndDate)
            {
                throw new ArgumentException(
                    $"Expected acquisition date for '{line.Description}' " +
                    "must fall within the budget period.");
            }
        }

        var budgetCode = request.BudgetCode?.Trim().ToUpperInvariant()
            ?? string.Empty;

        if (await _repository.ExistsByCodeAsync(
                tenantId,
                companyId,
                accountingBookId,
                budgetCode,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "A budget with this code already exists.");
        }

        var totalBudgetAmount = request.Lines.Sum(line =>
            decimal.Round(
                decimal.Round(
                    line.UnitBudgetAmount,
                    2,
                    MidpointRounding.AwayFromZero) *
                line.PlannedQuantity,
                2,
                MidpointRounding.AwayFromZero));

        var budget = new FixedAssetBudget(
            tenantId,
            companyId,
            accountingBookId,
            budgetCode,
            request.Name,
            request.Description,
            request.FiscalYear,
            request.StartDate,
            request.EndDate,
            request.CurrencyCode,
            totalBudgetAmount,
            userId);

        var budgetLines = request.Lines.Select(line =>
            new FixedAssetBudgetLine(
                tenantId,
                budget.Id,
                line.CategoryId,
                line.Description,
                line.ExpectedAcquisitionDate,
                line.PlannedQuantity,
                line.UnitBudgetAmount))
            .ToList();

        await _repository.AddAsync(budget, cancellationToken);

        await _repository.AddLinesAsync(
            budgetLines,
            cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        var lineResponses = budgetLines.Select(x =>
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

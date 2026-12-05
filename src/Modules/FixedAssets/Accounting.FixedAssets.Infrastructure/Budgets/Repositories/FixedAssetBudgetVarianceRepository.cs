
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Budgets.Entities;
using Accounting.FixedAssets.Domain.Budgets.Enums;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetBudgetVarianceRepository
    : IFixedAssetBudgetVarianceRepository
{
    private readonly AppDbContext _context;

    public FixedAssetBudgetVarianceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetBudgetVarianceResponse> GetVarianceAsync(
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

        if (query.FiscalYear < 2000 || query.FiscalYear > 9999)
            throw new ArgumentException("Invalid fiscal year.");

        var budgets = await _context.Set<FixedAssetBudget>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.FiscalYear == query.FiscalYear &&
                (x.Status == FixedAssetBudgetStatus.Approved ||
                 x.Status == FixedAssetBudgetStatus.Closed))
            .Select(x => new
            {
                x.Id,
                x.StartDate,
                x.EndDate,
                x.CurrencyCode
            })
            .ToListAsync(cancellationToken);

        if (budgets.Count == 0)
            throw new KeyNotFoundException(
                "No approved or closed fixed asset budget was found for this fiscal year.");

        var currencies = budgets
            .Select(x => x.CurrencyCode)
            .Distinct()
            .ToList();

        if (currencies.Count != 1)
            throw new InvalidOperationException(
                "Budget variance cannot combine multiple currencies.");

        var currencyCode = currencies[0];

        var budgetIds = budgets.Select(x => x.Id).ToList();

        var budgetLines = await (
            from line in _context.Set<FixedAssetBudgetLine>().AsNoTracking()
            join budget in _context.Set<FixedAssetBudget>().AsNoTracking()
                on line.BudgetId equals budget.Id
            where line.TenantId == tenantId &&
                  budgetIds.Contains(budget.Id) &&
                  (!query.CategoryId.HasValue ||
                   line.CategoryId == query.CategoryId.Value)
            select new
            {
                line.CategoryId,
                line.TotalBudgetAmount,
                line.PlannedQuantity
            })
            .ToListAsync(cancellationToken);

        var startDate = budgets.Min(x => x.StartDate);
        var endDate = budgets.Max(x => x.EndDate);

        var actualAssets = await _context.Set<FixedAsset>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.CapitalizationDate.HasValue &&
                x.CapitalizationDate.Value >= startDate &&
                x.CapitalizationDate.Value <= endDate &&
                (!query.CategoryId.HasValue ||
                 x.CategoryId == query.CategoryId.Value))
            .Select(x => new
            {
                x.CategoryId,
                x.AcquisitionCost,
                x.CurrencyCode
            })
            .ToListAsync(cancellationToken);

        if (actualAssets.Any(x => x.CurrencyCode != currencyCode))
            throw new InvalidOperationException(
                "Actual asset acquisitions contain currencies different from the budget currency. Currency conversion is required.");

        var budgetByCategory = budgetLines
            .GroupBy(x => x.CategoryId)
            .ToDictionary(
                x => x.Key,
                x => new
                {
                    Amount = x.Sum(y => y.TotalBudgetAmount),
                    Quantity = x.Sum(y => y.PlannedQuantity)
                });

        var actualByCategory = actualAssets
            .GroupBy(x => x.CategoryId)
            .ToDictionary(
                x => x.Key,
                x => new
                {
                    Amount = x.Sum(y => y.AcquisitionCost),
                    Quantity = x.Count()
                });

        var categoryIds = budgetByCategory.Keys
            .Union(actualByCategory.Keys)
            .Distinct()
            .ToList();

        var categories = await _context.Set<FixedAssetCategory>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                categoryIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                x.Code,
                x.Name
            })
            .ToListAsync(cancellationToken);

        var categoryLookup = categories.ToDictionary(x => x.Id);

        var lines = categoryIds
            .Where(categoryLookup.ContainsKey)
            .Select(categoryId =>
            {
                var budget = budgetByCategory.GetValueOrDefault(categoryId);
                var actual = actualByCategory.GetValueOrDefault(categoryId);

                var budgetAmount = budget?.Amount ?? 0m;
                var actualAmount = actual?.Amount ?? 0m;
                var plannedQuantity = budget?.Quantity ?? 0;
                var actualQuantity = actual?.Quantity ?? 0;

                return new FixedAssetBudgetVarianceLineResponse(
                    categoryId,
                    categoryLookup[categoryId].Code,
                    categoryLookup[categoryId].Name,
                    budgetAmount,
                    actualAmount,
                    budgetAmount - actualAmount,
                    budgetAmount == 0
                        ? (actualAmount == 0 ? 0m : 100m)
                        : decimal.Round(
                            actualAmount / budgetAmount * 100m,
                            2,
                            MidpointRounding.AwayFromZero),
                    plannedQuantity,
                    actualQuantity,
                    plannedQuantity - actualQuantity);
            })
            .OrderBy(x => x.CategoryCode)
            .ToList();

        var totalBudget = lines.Sum(x => x.BudgetAmount);
        var totalActual = lines.Sum(x => x.ActualAmount);

        return new FixedAssetBudgetVarianceResponse(
            query.FiscalYear,
            currencyCode,
            totalBudget,
            totalActual,
            totalBudget - totalActual,
            totalBudget == 0
                ? (totalActual == 0 ? 0m : 100m)
                : decimal.Round(
                    totalActual / totalBudget * 100m,
                    2,
                    MidpointRounding.AwayFromZero),
            lines);
    }
}

using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipPortfolioDashboardService
    : IFixedAssetCipPortfolioDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;

    public FixedAssetCipPortfolioDashboardService(
        IFixedAssetCipProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<FixedAssetCipPortfolioDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var currencies = projects
            .Select(x => x.CurrencyCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (currencies.Count > 1)
            throw new InvalidOperationException(
                "The portfolio dashboard cannot aggregate projects with different currencies.");

        var currencyCode = currencies.FirstOrDefault() ?? "AED";

        var totalApprovedBudget = projects.Sum(x => x.ApprovedBudget ?? 0m);
        var totalAccumulatedCost = projects.Sum(x => x.TotalAccumulatedCost);

        var budgetUtilization = totalApprovedBudget > 0m
            ? totalAccumulatedCost / totalApprovedBudget * 100m
            : 0m;

        return new FixedAssetCipPortfolioDashboardResponse(
            TotalProjects: projects.Count,
            ActiveProjects: projects.Count(x =>
                string.Equals(x.Status, "Open", StringComparison.OrdinalIgnoreCase)),
            CompletedProjects: projects.Count(x =>
                string.Equals(x.Status, "Completed", StringComparison.OrdinalIgnoreCase)),
            CapitalizedProjects: projects.Count(x =>
                string.Equals(x.Status, "Capitalized", StringComparison.OrdinalIgnoreCase)),
            CancelledProjects: projects.Count(x =>
                string.Equals(x.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)),
            OverBudgetProjects: projects.Count(x =>
                x.ApprovedBudget.HasValue &&
                x.TotalAccumulatedCost > x.ApprovedBudget.Value),
            TotalApprovedBudget: totalApprovedBudget,
            TotalAccumulatedCost: totalAccumulatedCost,
            TotalBudgetVariance: totalApprovedBudget - totalAccumulatedCost,
            AverageBudgetUtilizationPercentage: budgetUtilization,
            TotalCapitalizedValue: projects
                .Where(x => string.Equals(
                    x.Status, "Capitalized", StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.TotalAccumulatedCost),
            CurrencyCode: currencyCode,
            GeneratedAtUtc: DateTime.UtcNow);
    }
}
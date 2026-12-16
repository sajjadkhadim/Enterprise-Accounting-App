using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetDashboardService
    : IFixedAssetCipBudgetDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;

    public FixedAssetCipBudgetDashboardService(
        IFixedAssetCipProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<FixedAssetCipBudgetDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var budgetedProjects = projects
            .Where(x => x.ApprovedBudget.HasValue)
            .ToList();

        var projectBudgets = budgetedProjects
            .Select(x => new FixedAssetCipProjectBudgetResponse(
                x.Id,
                x.ProjectCode,
                x.ProjectName,
                x.ApprovedBudget!.Value,
                x.TotalAccumulatedCost,
                x.BudgetVariance,
                x.BudgetUtilizationPercentage,
                x.CurrencyCode,
                x.BudgetApprovedByUserId,
                x.BudgetApprovedAtUtc,
                x.TotalAccumulatedCost > x.ApprovedBudget.Value))
            .ToList();

        var totalApprovedBudget = budgetedProjects.Sum(
            x => x.ApprovedBudget!.Value);

        var totalAccumulatedCost = budgetedProjects.Sum(
            x => x.TotalAccumulatedCost);

        var totalRemainingBudget =
            totalApprovedBudget - totalAccumulatedCost;

        var utilizationPercentage = totalApprovedBudget > 0
            ? Math.Round(
                totalAccumulatedCost / totalApprovedBudget * 100m,
                2)
            : 0m;

        var currencyCode = budgetedProjects
            .Select(x => x.CurrencyCode)
            .FirstOrDefault() ?? "AED";

        return new FixedAssetCipBudgetDashboardResponse(
            TotalProjects: projects.Count,
            ProjectsWithApprovedBudget: budgetedProjects.Count,
            OverBudgetProjects: budgetedProjects.Count(
                x => x.TotalAccumulatedCost > x.ApprovedBudget!.Value),
            TotalApprovedBudget: totalApprovedBudget,
            TotalAccumulatedCost: totalAccumulatedCost,
            TotalRemainingBudget: totalRemainingBudget,
            OverallBudgetUtilizationPercentage: utilizationPercentage,
            CurrencyCode: currencyCode,
            GeneratedAtUtc: DateTime.UtcNow,
            ProjectBudgets: projectBudgets);
    }
}
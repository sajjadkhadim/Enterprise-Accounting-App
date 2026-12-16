using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastDashboardService : IFixedAssetCipBudgetForecastDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetForecastService _forecastService;

    public FixedAssetCipBudgetForecastDashboardService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetForecastService forecastService)
    {
        _projectRepository = projectRepository;
        _forecastService = forecastService;
    }

    public async Task<FixedAssetCipBudgetForecastDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company IDs are required.");

        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var eligibleProjects = projects
            .Where(x =>
                x.Status == "Open" &&
                x.ApprovedBudget.HasValue &&
                x.ApprovedBudget.Value > 0 &&
                x.ExpectedCompletionDateUtc.HasValue)
            .ToList();

        var forecasts = new List<FixedAssetCipBudgetForecastResponse>();

        foreach (var project in eligibleProjects)
        {
            var forecast = await _forecastService.ForecastProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            forecasts.Add(forecast);
        }

        var totalBudget = forecasts.Sum(x => x.ApprovedBudget);
        var totalAccumulated = forecasts.Sum(x => x.TotalAccumulatedCost);
        var totalForecasted = forecasts.Sum(x => x.ForecastedTotalCost);

        var totalVariance = Math.Round(
            totalBudget - totalForecasted, 2);

        var averageUtilization = totalBudget > 0
            ? Math.Round(totalForecasted / totalBudget * 100m, 2)
            : 0m;

        return new FixedAssetCipBudgetForecastDashboardResponse(
            forecasts.Count,
            forecasts.Count(x => x.IsForecastOverBudget),
            totalBudget,
            totalAccumulated,
            totalForecasted,
            totalVariance,
            averageUtilization,
            forecasts.FirstOrDefault()?.CurrencyCode ?? "AED",
            DateTime.UtcNow,
            forecasts
                .OrderByDescending(x => x.ForecastedBudgetUtilizationPercentage)
                .ToList());
    }
}
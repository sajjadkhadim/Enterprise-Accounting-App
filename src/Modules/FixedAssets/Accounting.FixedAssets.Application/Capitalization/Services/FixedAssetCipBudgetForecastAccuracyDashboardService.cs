
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastAccuracyDashboardService
    : IFixedAssetCipBudgetForecastAccuracyDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetForecastAccuracyService
        _accuracyService;

    public FixedAssetCipBudgetForecastAccuracyDashboardService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetForecastAccuracyService accuracyService)
    {
        _projectRepository = projectRepository;
        _accuracyService = accuracyService;
    }

    public async Task<FixedAssetCipBudgetForecastAccuracyDashboardResponse>
        GetDashboardAsync(
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException(
                "Tenant and company IDs are required.");

        var projects = await _projectRepository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        var completedProjects = projects
            .Where(x => x.ActualCompletionDateUtc.HasValue)
            .ToList();

        var accuracies =
            new List<FixedAssetCipBudgetForecastAccuracyResponse>();

        foreach (var project in completedProjects)
        {
            try
            {
                var accuracy = await _accuracyService.GetProjectAccuracyAsync(
                    tenantId,
                    companyId,
                    project.Id,
                    cancellationToken);

                accuracies.Add(accuracy);
            }
            catch (InvalidOperationException)
            {
                // Projects without eligible forecast history are excluded.
            }
        }

        var totalActualCost = accuracies.Sum(x => x.LatestActualCost);
        var totalForecastedCost =
            accuracies.Sum(x => x.LatestForecastedCost);

        var totalVariance = Math.Round(
            totalActualCost - totalForecastedCost, 2);

        var averageAccuracy = accuracies.Count > 0
            ? Math.Round(
                accuracies.Average(x => x.AverageAccuracyPercentage), 2)
            : 0m;

        var averageAbsoluteVariance = accuracies.Count > 0
            ? Math.Round(
                accuracies.Average(x => x.AverageAbsoluteVariance), 2)
            : 0m;

        var currencyCode = accuracies.FirstOrDefault()?.CurrencyCode ?? "AED";

        return new FixedAssetCipBudgetForecastAccuracyDashboardResponse(
            completedProjects.Count,
            accuracies.Count,
            accuracies.Count(x => x.LatestVariance > 0),
            accuracies.Count(x => x.LatestVariance < 0),
            averageAccuracy,
            averageAbsoluteVariance,
            totalForecastedCost,
            totalActualCost,
            totalVariance,
            currencyCode,
            DateTime.UtcNow,
            accuracies
                .OrderBy(x => x.AverageAccuracyPercentage)
                .ToList());
    }
}

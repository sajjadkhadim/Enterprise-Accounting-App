
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastTrendService
    : IFixedAssetCipBudgetForecastTrendService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetForecastSnapshotRepository _snapshotRepository;

    public FixedAssetCipBudgetForecastTrendService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetForecastSnapshotRepository snapshotRepository)
    {
        _projectRepository = projectRepository;
        _snapshotRepository = snapshotRepository;
    }

    public async Task<FixedAssetCipBudgetForecastTrendResponse> GetProjectTrendAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (projectId == Guid.Empty)
            throw new ArgumentException("Project ID is required.");

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        var snapshots = await _snapshotRepository.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        var orderedSnapshots = snapshots
            .OrderBy(x => x.ForecastedAtUtc)
            .ToList();

        if (orderedSnapshots.Count == 0)
            throw new InvalidOperationException(
                "No forecast history exists for this project.");

        var first = orderedSnapshots[0];
        var latest = orderedSnapshots[^1];

        if (orderedSnapshots.Any(x =>
                !string.Equals(
                    x.CurrencyCode,
                    latest.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "Forecast history contains inconsistent currencies.");
        }

        var forecastCostChange =
            latest.ForecastedTotalCost - first.ForecastedTotalCost;

        var actualCostChange =
            latest.ActualCostAtForecast - first.ActualCostAtForecast;

        var forecastCostChangePercentage =
            first.ForecastedTotalCost > 0
                ? Math.Round(
                    forecastCostChange / first.ForecastedTotalCost * 100m, 2)
                : 0m;

        var actualCostChangePercentage =
            first.ActualCostAtForecast > 0
                ? Math.Round(
                    actualCostChange / first.ActualCostAtForecast * 100m, 2)
                : 0m;

        var latestVariance =
            latest.ApprovedBudget - latest.ForecastedTotalCost;

        var latestUtilization =
            latest.ApprovedBudget > 0
                ? Math.Round(
                    latest.ForecastedTotalCost / latest.ApprovedBudget * 100m, 2)
                : 0m;

        var trendDirection = forecastCostChange switch
        {
            > 0 => "Increasing",
            < 0 => "Decreasing",
            _ => "Stable"
        };

        var trendPoints = orderedSnapshots
            .Select(snapshot =>
            {
                var variance =
                    snapshot.ApprovedBudget - snapshot.ForecastedTotalCost;

                var utilization = snapshot.ApprovedBudget > 0
                    ? Math.Round(
                        snapshot.ForecastedTotalCost /
                        snapshot.ApprovedBudget * 100m, 2)
                    : 0m;

                return new FixedAssetCipBudgetForecastTrendPoint(
                    snapshot.ForecastedAtUtc,
                    snapshot.ActualCostAtForecast,
                    snapshot.ForecastedTotalCost,
                    snapshot.ApprovedBudget,
                    variance,
                    utilization);
            })
            .ToList();

        return new FixedAssetCipBudgetForecastTrendResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            latest.CurrencyCode,
            orderedSnapshots.Count,
            first.ForecastedAtUtc,
            latest.ForecastedAtUtc,
            first.ForecastedTotalCost,
            latest.ForecastedTotalCost,
            first.ActualCostAtForecast,
            latest.ActualCostAtForecast,
            forecastCostChange,
            forecastCostChangePercentage,
            actualCostChange,
            actualCostChangePercentage,
            latestVariance,
            latestUtilization,
            trendDirection,
            DateTime.UtcNow,
            trendPoints);
    }
}

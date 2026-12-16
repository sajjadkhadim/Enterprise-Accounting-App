
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastAccuracyService
    : IFixedAssetCipBudgetForecastAccuracyService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipBudgetForecastSnapshotRepository
        _snapshotRepository;

    public FixedAssetCipBudgetForecastAccuracyService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipBudgetForecastSnapshotRepository snapshotRepository)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _snapshotRepository = snapshotRepository;
    }

    public async Task<FixedAssetCipBudgetForecastAccuracyResponse>
        GetProjectAccuracyAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            projectId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and project IDs are required.");
        }

        var project = await _projectRepository.GetByIdAsync(
            tenantId, companyId, projectId, cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        if (!project.ActualCompletionDateUtc.HasValue)
            throw new InvalidOperationException(
                "Forecast accuracy can only be measured after the project has an actual completion date.");

        var snapshots = await _snapshotRepository.GetByProjectAsync(
            tenantId, companyId, projectId, cancellationToken);

        var completedSnapshots = snapshots
            .Where(x =>
                x.ForecastedAtUtc <= project.ActualCompletionDateUtc.Value)
            .OrderBy(x => x.ForecastedAtUtc)
            .ToList();

        if (completedSnapshots.Count == 0)
            throw new InvalidOperationException(
                "No historical forecast snapshots are available for this completed project.");

        var costs = await _costRepository.GetByProjectAsync(
            tenantId, companyId, projectId, cancellationToken);

        var actualCompletionDate =
            project.ActualCompletionDateUtc.Value.Date;

        var actualCost = costs
            .Where(x => x.TransactionDateUtc.Date <= actualCompletionDate)
            .Sum(x => x.Amount);

        var absoluteVariances = completedSnapshots
            .Select(x => Math.Abs(actualCost - x.ForecastedTotalCost))
            .ToList();

        var accuracyPercentages = completedSnapshots
            .Select(x => CalculateAccuracy(
                x.ForecastedTotalCost, actualCost))
            .ToList();

        var latestSnapshot = completedSnapshots[^1];

        var latestVariance = Math.Round(
            actualCost - latestSnapshot.ForecastedTotalCost, 2);

        var latestVariancePercentage = actualCost > 0
            ? Math.Round(latestVariance / actualCost * 100m, 2)
            : 0m;

        return new FixedAssetCipBudgetForecastAccuracyResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            project.CurrencyCode,
            completedSnapshots.Count,
            Math.Round(absoluteVariances.Average(), 2),
            Math.Round(accuracyPercentages.Average(), 2),
            latestSnapshot.ForecastedTotalCost,
            actualCost,
            latestVariance,
            latestVariancePercentage,
            DateTime.UtcNow);
    }

    private static decimal CalculateAccuracy(
        decimal forecastedCost,
        decimal actualCost)
    {
        if (actualCost == 0)
            return forecastedCost == 0 ? 100m : 0m;

        var errorPercentage =
            Math.Abs(actualCost - forecastedCost) / actualCost * 100m;

        return Math.Round(Math.Max(0m, 100m - errorPercentage), 2);
    }
}

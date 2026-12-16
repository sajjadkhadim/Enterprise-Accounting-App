using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastService : IFixedAssetCipBudgetForecastService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipBudgetForecastSnapshotRepository _snapshotRepository;

    public FixedAssetCipBudgetForecastService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipBudgetForecastSnapshotRepository snapshotRepository)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _snapshotRepository = snapshotRepository;
    }

    public async Task<FixedAssetCipBudgetForecastResponse> ForecastProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            projectId == Guid.Empty)
        {
            throw new ArgumentException("Tenant, company, and project IDs are required.");
        }

        var project = await _projectRepository.GetByIdAsync(
            tenantId, companyId, projectId, cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        if (project.Status != "Open")
            throw new InvalidOperationException(
                "Forecasting is only available for open CIP projects.");

        if (!project.ApprovedBudget.HasValue ||
            project.ApprovedBudget.Value <= 0)
        {
            throw new InvalidOperationException(
                "An approved project budget is required for forecasting.");
        }

        if (!project.ExpectedCompletionDateUtc.HasValue)
            throw new InvalidOperationException(
                "An expected completion date is required for forecasting.");

        var costs = await _costRepository.GetByProjectAsync(
            tenantId, companyId, projectId, cancellationToken);

        var today = DateTime.UtcNow.Date;
        var expectedCompletionDate =
            project.ExpectedCompletionDateUtc.Value.Date;

        var remainingDays = Math.Max(
            0,
            (expectedCompletionDate - today).Days);

        decimal averageDailyCost = 0m;

        if (costs.Count > 0)
        {
            var firstCostDate = costs.Min(x => x.TransactionDateUtc).Date;
            var elapsedDays = Math.Max(1, (today - firstCostDate).Days + 1);

            var historicalCost = costs
                .Where(x => x.TransactionDateUtc.Date <= today)
                .Sum(x => x.Amount);

            averageDailyCost = Math.Round(
                historicalCost / elapsedDays, 2);
        }

        var forecastedTotalCost = Math.Round(
            project.TotalAccumulatedCost +
            averageDailyCost * remainingDays, 2);

        var approvedBudget = project.ApprovedBudget.Value;

        var forecastedVariance = Math.Round(
            approvedBudget - forecastedTotalCost, 2);

        var forecastedUtilization = Math.Round(
            forecastedTotalCost / approvedBudget * 100m, 2);

        var forecastedAtUtc = DateTime.UtcNow;

        var snapshot = new FixedAssetCipBudgetForecastSnapshot(
            tenantId,
            companyId,
            project.Id,
            forecastedAtUtc,
            expectedCompletionDate,
            approvedBudget,
            project.TotalAccumulatedCost,
            forecastedTotalCost,
            project.CurrencyCode);

        await _snapshotRepository.AddAsync(snapshot, cancellationToken);

        await _snapshotRepository.SaveChangesAsync(cancellationToken);

        return new FixedAssetCipBudgetForecastResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            project.CurrencyCode,
            approvedBudget,
            project.TotalAccumulatedCost,
            averageDailyCost,
            remainingDays,
            forecastedTotalCost,
            forecastedVariance,
            forecastedUtilization,
            forecastedTotalCost > approvedBudget,
            forecastedAtUtc);

    }
}
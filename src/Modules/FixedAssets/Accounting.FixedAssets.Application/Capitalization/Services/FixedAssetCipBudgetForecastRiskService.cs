
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastRiskService
    : IFixedAssetCipBudgetForecastRiskService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;

    public FixedAssetCipBudgetForecastRiskService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
    }

    public async Task<FixedAssetCipBudgetForecastRiskResponse> AssessProjectRiskAsync(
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
            tenantId, companyId, projectId, cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        var costs = await _costRepository.GetByProjectAsync(
            tenantId, companyId, projectId, cancellationToken);

        var now = DateTime.UtcNow;
        var today = now.Date;

        decimal? forecastedTotalCost = null;
        decimal? forecastedBudgetVariance = null;

        var budgetRisk = "Low";
        var scheduleRisk = "Unknown";

        var riskFactors = new List<string>();
        var recommendedActions = new List<string>();

        var budget = project.ApprovedBudget ?? 0m;
        var utilization = project.BudgetUtilizationPercentage;

        if (budget <= 0)
        {
            budgetRisk = "Unknown";
            riskFactors.Add("The project has no approved budget.");
            recommendedActions.Add(
                "Obtain and approve a project budget.");
        }
        else
        {
            if (utilization >= 100m)
            {
                budgetRisk = "High";
                riskFactors.Add("Accumulated costs have reached or exceeded the approved budget.");
                recommendedActions.Add(
                    "Review project spending and obtain budget approval before further commitments.");
            }
            else if (utilization >= 80m)
            {
                budgetRisk = "Medium";
                riskFactors.Add("At least 80% of the approved budget has been consumed.");
                recommendedActions.Add(
                    "Review remaining commitments and monitor costs closely.");
            }

            if (project.Status == "Open" &&
                project.ExpectedCompletionDateUtc.HasValue)
            {
                var historicalCosts = costs
                    .Where(x => x.TransactionDateUtc.Date <= today)
                    .ToList();

                if (historicalCosts.Count > 0)
                {
                    var firstCostDate = historicalCosts.Min(
                        x => x.TransactionDateUtc.Date);

                    var elapsedDays = Math.Max(
                        1,
                        (today - firstCostDate).Days + 1);

                    var historicalTotal = historicalCosts.Sum(x => x.Amount);
                    var averageDailyCost = historicalTotal / elapsedDays;

                    var remainingDays = Math.Max(
                        0,
                        (project.ExpectedCompletionDateUtc.Value.Date - today).Days);

                    forecastedTotalCost = Math.Round(
                        project.TotalAccumulatedCost +
                        averageDailyCost * remainingDays,
                        2);

                    forecastedBudgetVariance = Math.Round(
                        budget - forecastedTotalCost.Value,
                        2);

                    var forecastedUtilization = budget > 0
                        ? forecastedTotalCost.Value / budget * 100m
                        : 0m;

                    if (forecastedUtilization >= 100m && budget > 0)
                    {
                        budgetRisk = "High";
                        riskFactors.Add(
                            "The projected final cost exceeds the approved budget.");
                        recommendedActions.Add(
                            "Prepare a cost reduction plan or request additional budget approval.");
                    }
                    else if (forecastedUtilization >= 80m &&
                             budgetRisk == "Low" &&
                             budget > 0)
                    {
                        budgetRisk = "Medium";
                        riskFactors.Add(
                            "The projected final cost is approaching the approved budget.");
                        recommendedActions.Add(
                            "Review the spending forecast and identify potential savings.");
                    }
                }
            }
        }

        int? daysUntilCompletion = null;
        var isOverdue = false;

        if (project.ExpectedCompletionDateUtc.HasValue)
        {
            daysUntilCompletion =
                (project.ExpectedCompletionDateUtc.Value.Date - today).Days;

            isOverdue = project.Status == "Open" &&
                        daysUntilCompletion.Value < 0;

            if (project.Status != "Open")
            {
                scheduleRisk = "Not Applicable";
            }
            else if (isOverdue)
            {
                scheduleRisk = "High";
                riskFactors.Add("The project has passed its expected completion date.");
                recommendedActions.Add(
                    "Review outstanding work and establish a revised completion plan.");
            }
            else if (daysUntilCompletion.Value <= 7)
            {
                scheduleRisk = "High";
                riskFactors.Add("The expected completion date is within seven days.");
                recommendedActions.Add(
                    "Review remaining activities and confirm completion readiness.");
            }
            else if (daysUntilCompletion.Value <= 30)
            {
                scheduleRisk = "Medium";
                riskFactors.Add("The expected completion date is within 30 days.");
                recommendedActions.Add(
                    "Monitor outstanding activities against the completion deadline.");
            }
            else
            {
                scheduleRisk = "Low";
            }
        }
        else if (project.Status == "Open")
        {
            riskFactors.Add("The project has no expected completion date.");
            recommendedActions.Add(
                "Set an expected completion date and establish a delivery schedule.");
        }

        var overallRisk = budgetRisk == "High" || scheduleRisk == "High"
            ? "High"
            : budgetRisk == "Medium" || scheduleRisk == "Medium"
                ? "Medium"
                : budgetRisk == "Unknown" || scheduleRisk == "Unknown"
                    ? "Unknown"
                    : "Low";

        return new FixedAssetCipBudgetForecastRiskResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            project.CurrencyCode,
            overallRisk,
            budgetRisk,
            scheduleRisk,
            budget,
            project.TotalAccumulatedCost,
            utilization,
            forecastedTotalCost,
            forecastedBudgetVariance,
            project.ExpectedCompletionDateUtc,
            daysUntilCompletion,
            isOverdue,
            riskFactors,
            recommendedActions,
            now);
    }
}

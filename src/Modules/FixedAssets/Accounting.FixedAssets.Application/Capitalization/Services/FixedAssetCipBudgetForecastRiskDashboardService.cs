using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetForecastRiskDashboardService
    : IFixedAssetCipBudgetForecastRiskDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetForecastRiskService _riskService;

    public FixedAssetCipBudgetForecastRiskDashboardService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetForecastRiskService riskService)
    {
        _projectRepository = projectRepository;
        _riskService = riskService;
    }

    public async Task<FixedAssetCipBudgetForecastRiskDashboardResponse> GetDashboardAsync(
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

        var projectRisks = new List<FixedAssetCipBudgetForecastRiskResponse>();

        foreach (var project in projects)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!string.Equals(project.Status, "Open", StringComparison.OrdinalIgnoreCase))
                continue;

            var risk = await _riskService.AssessProjectRiskAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            projectRisks.Add(risk);
        }

        var currencies = projectRisks
            .Select(x => x.CurrencyCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (currencies.Count > 1)
            throw new InvalidOperationException(
                "The dashboard cannot aggregate projects with different currencies.");

        var currencyCode = currencies.FirstOrDefault() ?? "AED";

        return new FixedAssetCipBudgetForecastRiskDashboardResponse(
            TotalProjectsAssessed: projectRisks.Count,
            HighRiskProjects: projectRisks.Count(x => x.OverallRiskLevel == "High"),
            MediumRiskProjects: projectRisks.Count(x => x.OverallRiskLevel == "Medium"),
            LowRiskProjects: projectRisks.Count(x => x.OverallRiskLevel == "Low"),
            UnknownRiskProjects: projectRisks.Count(x => x.OverallRiskLevel == "Unknown"),
            OverdueProjects: projectRisks.Count(x => x.IsOverdue),
            ForecastOverBudgetProjects: projectRisks.Count(
                x => x.ForecastedBudgetVariance.HasValue &&
                     x.ForecastedBudgetVariance.Value < 0),
            TotalApprovedBudget: projectRisks.Sum(x => x.ApprovedBudget),
            TotalForecastedCost: projectRisks.Sum(x => x.ForecastedTotalCost ?? 0m),
            CurrencyCode: currencyCode,
            GeneratedAtUtc: DateTime.UtcNow,
            ProjectRisks: projectRisks
                .OrderByDescending(x => x.OverallRiskLevel == "High")
                .ThenByDescending(x => x.IsOverdue)
                .ThenByDescending(x => x.ForecastedBudgetVariance ?? 0m)
                .ToList());
    }
}
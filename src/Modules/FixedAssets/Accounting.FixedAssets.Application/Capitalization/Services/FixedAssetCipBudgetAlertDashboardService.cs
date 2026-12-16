using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetAlertDashboardService
    : IFixedAssetCipBudgetAlertDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetAlertRepository _alertRepository;

    public FixedAssetCipBudgetAlertDashboardService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetAlertRepository alertRepository)
    {
        _projectRepository = projectRepository;
        _alertRepository = alertRepository;
    }

    public async Task<FixedAssetCipBudgetAlertDashboardResponse>
        GetDashboardAsync(
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var allAlerts = new List<FixedAssetCipBudgetAlertResponse>();

        foreach (var project in projects)
        {
            var alerts = await _alertRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            allAlerts.AddRange(alerts.Select(alert =>
                new FixedAssetCipBudgetAlertResponse(
                    alert.Id,
                    alert.CipProjectId,
                    alert.AlertType,
                    alert.ApprovedBudget,
                    alert.AccumulatedCost,
                    alert.UtilizationPercentage,
                    alert.CreatedAtUtc,
                    alert.IsAcknowledged,
                    alert.AcknowledgedByUserId,
                    alert.AcknowledgedAtUtc,
                    alert.Severity,
                    alert.EscalationLevel,
                    alert.LastEscalatedAtUtc,
                    alert.IsResolved,
                    alert.ResolvedByUserId,
                    alert.ResolvedAtUtc)));
        }

        var orderedAlerts = allAlerts
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();

        return new FixedAssetCipBudgetAlertDashboardResponse(
            TotalAlerts: orderedAlerts.Count,
            ThresholdAlerts: orderedAlerts.Count(
                x => x.AlertType == "BudgetThresholdReached"),
            OverBudgetAlerts: orderedAlerts.Count(
                x => x.AlertType == "BudgetExceeded"),
            AcknowledgedAlerts: orderedAlerts.Count(
                x => x.IsAcknowledged),
            UnacknowledgedAlerts: orderedAlerts.Count(
                x => !x.IsAcknowledged),
            GeneratedAtUtc: DateTime.UtcNow,
            RecentAlerts: orderedAlerts.Take(10).ToList());
    }
}
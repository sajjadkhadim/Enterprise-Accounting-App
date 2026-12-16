using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Exceptions;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Domain.Enums;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetAlertService : IFixedAssetCipBudgetAlertService
{
    private const decimal AlertThreshold = 80m;

    private const string ThresholdAlert = "BudgetThresholdReached";
    private const string ExceededAlert = "BudgetExceeded";

    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetAlertRepository _alertRepository;
    private readonly IFixedAssetCipBudgetNotificationSettingsRepository _notificationSettingsRepository;
    private readonly INotificationService _notificationService;

    public FixedAssetCipBudgetAlertService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetAlertRepository alertRepository,
        IFixedAssetCipBudgetNotificationSettingsRepository notificationSettingsRepository,
        INotificationService notificationService)
    {
        _projectRepository = projectRepository;
        _alertRepository = alertRepository;
        _notificationSettingsRepository = notificationSettingsRepository;
        _notificationService = notificationService;
    }

    public async Task<IReadOnlyList<FixedAssetCipBudgetAlertResponse>> GenerateAlertsAsync(
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var newlyCreatedAlerts = new List<(FixedAssetCipBudgetAlert Alert, string ProjectName)>();

        foreach (var project in projects)
        {
            if (!project.ApprovedBudget.HasValue ||
                project.ApprovedBudget.Value <= 0)
                continue;

            var utilization = project.BudgetUtilizationPercentage;

            var alertType = utilization >= 100m
                ? ExceededAlert
                : utilization >= AlertThreshold
                    ? ThresholdAlert
                    : null;

            if (alertType is null)
                continue;

            var existingAlerts = await _alertRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            // Avoid regenerating an alert of the same type.
            if (existingAlerts.Any(x => x.AlertType == alertType))
                continue;

            var alert = new FixedAssetCipBudgetAlert(
                tenantId,
                companyId,
                project.Id,
                alertType,
                project.ApprovedBudget.Value,
                project.TotalAccumulatedCost,
                utilization);

            await _alertRepository.AddAsync(
                alert,
                cancellationToken);

            newlyCreatedAlerts.Add((alert, project.ProjectName));


        }

        await _alertRepository.SaveChangesAsync(cancellationToken);

        foreach (var item in newlyCreatedAlerts)
        {
            await SendNotificationsAsync(
                tenantId,
                companyId,
                item.Alert,
                item.ProjectName,
                cancellationToken);
        }

        var results = new List<FixedAssetCipBudgetAlertResponse>();

        foreach (var project in projects)
        {
            var alerts = await _alertRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            results.AddRange(alerts.Select(MapToResponse));
        }

        return results
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();
    }

    public async Task<IReadOnlyList<FixedAssetCipBudgetAlertResponse>>
        GetProjectAlertsAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        var alerts = await _alertRepository.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return alerts.Select(MapToResponse).ToList();
    }

    public async Task<FixedAssetCipBudgetAlertResponse> AcknowledgeAlertAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid alertId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        var alert = await _alertRepository.GetByIdAsync(
            tenantId,
            companyId,
            alertId,
            cancellationToken);

        if (alert is null)
            throw new InvalidOperationException(
                "CIP budget alert was not found.");

        alert.Acknowledge(userId);

        await _alertRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(alert);
    }

    private static FixedAssetCipBudgetAlertResponse MapToResponse(
      FixedAssetCipBudgetAlert alert)
    {
        return new FixedAssetCipBudgetAlertResponse(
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
            alert.ResolvedAtUtc);
    }

    public async Task<FixedAssetCipBudgetAlertResponse> ResolveAlertAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid alertId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty ||
            alertId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, user, and alert IDs are required.");
        }

        var alert = await _alertRepository.GetByIdAsync(
            tenantId,
            companyId,
            alertId,
            cancellationToken);

        if (alert is null)
            throw new InvalidOperationException("Budget alert was not found.");

        alert.Resolve(userId);

        await _alertRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(alert);
    }

    private async Task SendNotificationsAsync(
    Guid tenantId,
    Guid companyId,
    FixedAssetCipBudgetAlert alert,
    string projectName,
    CancellationToken cancellationToken)
    {
        var settings = await _notificationSettingsRepository.GetByCompanyAsync(
            tenantId,
            companyId,
            cancellationToken);

        if (settings is null ||
            !settings.NotificationsEnabled ||
            settings.Recipients.Count == 0)
        {
            return;
        }

        foreach (var recipient in settings.Recipients)
        {
            var deduplicationKey =
                $"CIP-BUDGET-ALERT:{alert.Id}:{recipient.UserId}";

            try
            {
                await _notificationService.CreateAsync(
                    tenantId,
                    companyId,
                    new CreateNotificationRequest(
                        recipient.UserId,
                        NotificationType.Alert,
                        NotificationChannel.InApp,
                        alert.AlertType == ExceededAlert
                            ? "CIP project budget exceeded"
                            : "CIP project budget threshold reached",
                        $"CIP project '{projectName}' has reached " +
                        $"{alert.UtilizationPercentage:N2}% budget utilization. " +
                        $"Accumulated cost: {alert.AccumulatedCost:N2}; " +
                        $"approved budget: {alert.ApprovedBudget:N2}.",
                        "FixedAssetCipBudgetAlert",
                        alert.Id,
                        deduplicationKey),
                    cancellationToken);
            }
            catch (DuplicateNotificationException)
            {
                // This recipient has already received this alert.
            }
        }
    }
}
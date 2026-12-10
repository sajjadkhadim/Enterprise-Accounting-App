using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Exceptions;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Accounting.FixedAssets.Infrastructure.Maintenance.Services;

public sealed class MaintenanceOverdueBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MaintenanceOverdueBackgroundService> _logger;

    public MaintenanceOverdueBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<MaintenanceOverdueBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Maintenance background service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessMaintenanceNotificationsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while processing maintenance notifications.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("Maintenance background service stopped.");
    }

    private async Task ProcessMaintenanceNotificationsAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var workOrderRepository = scope.ServiceProvider
            .GetRequiredService<IFixedAssetMaintenanceWorkOrderRepository>();

        var settingsRepository = scope.ServiceProvider
            .GetRequiredService<IFixedAssetMaintenanceNotificationSettingsRepository>();

        var recipientRepository = scope.ServiceProvider
            .GetRequiredService<IFixedAssetMaintenanceNotificationRecipientRepository>();

        var notificationService = scope.ServiceProvider
            .GetRequiredService<INotificationService>();

        var reminderService = scope.ServiceProvider
            .GetRequiredService<IFixedAssetMaintenanceReminderService>();

        var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

        // Process overdue work orders.
        var overdueCandidates = await workOrderRepository
            .GetOverdueCandidatesAsync(currentDate, cancellationToken);

        var processedCount = 0;
        var notificationCount = 0;
        var skippedCount = 0;

        foreach (var workOrder in overdueCandidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            workOrder.MarkOverdue(currentDate);
            processedCount++;

            var settings = await settingsRepository.GetAsync(
                workOrder.TenantId,
                workOrder.CompanyId,
                workOrder.AccountingBookId,
                cancellationToken);

            if (settings is null || !settings.IsEnabled)
            {
                skippedCount++;
                continue;
            }

            var recipients = await recipientRepository.GetByAccountingBookAsync(
                workOrder.TenantId,
                workOrder.CompanyId,
                workOrder.AccountingBookId,
                cancellationToken);

            var activeRecipients = recipients
                .Where(x => x.IsActive)
                .ToList();

            if (activeRecipients.Count == 0)
            {
                skippedCount++;
                continue;
            }

            foreach (var recipient in activeRecipients)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var request = new CreateNotificationRequest(
                    RecipientUserId: recipient.UserId,
                    Type: NotificationType.Reminder,
                    Channel: NotificationChannel.InApp,
                    Title: "Maintenance work order overdue",
                    Message: $"Maintenance work order {workOrder.WorkOrderNumber} - {workOrder.Title} was scheduled for {workOrder.ScheduledDate:yyyy-MM-dd} and is overdue.",
                    ReferenceType: "FixedAssetMaintenanceWorkOrder",
                    ReferenceId: workOrder.Id,
                    DeduplicationKey:
                        $"maintenance-overdue-{workOrder.Id}-{recipient.UserId}");

                try
                {
                    await notificationService.CreateAsync(
                        workOrder.TenantId,
                        workOrder.CompanyId,
                        request,
                        cancellationToken);

                    notificationCount++;
                }
                catch (DuplicateNotificationException)
                {
                    _logger.LogDebug(
                        "Overdue notification already exists for work order {WorkOrderId} and recipient {RecipientUserId}.",
                        workOrder.Id,
                        recipient.UserId);
                }
            }
        }

        await workOrderRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Maintenance overdue processing completed. Processed: {ProcessedCount}, Notifications: {NotificationCount}, Skipped: {SkippedCount}.",
            processedCount,
            notificationCount,
            skippedCount);

        // Process advance maintenance reminders.
        var advanceReminders = await reminderService.SendAdvanceRemindersAsync(
            currentDate,
            cancellationToken);

        _logger.LogInformation(
            "Created {AdvanceReminders} advance maintenance reminders.",
            advanceReminders);
    }
}
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class FixedAssetMaintenanceReminderService
    : IFixedAssetMaintenanceReminderService
{
    private readonly IFixedAssetMaintenanceNotificationSettingsRepository _settingsRepository;
    private readonly IFixedAssetMaintenanceScheduleRepository _scheduleRepository;
    private readonly IFixedAssetMaintenanceNotificationRecipientRepository _recipientRepository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<FixedAssetMaintenanceReminderService> _logger;

    public FixedAssetMaintenanceReminderService(
        IFixedAssetMaintenanceNotificationSettingsRepository settingsRepository,
        IFixedAssetMaintenanceScheduleRepository scheduleRepository,
        IFixedAssetMaintenanceNotificationRecipientRepository recipientRepository,
        INotificationService notificationService,
        ILogger<FixedAssetMaintenanceReminderService> logger)
    {
        _settingsRepository = settingsRepository;
        _scheduleRepository = scheduleRepository;
        _recipientRepository = recipientRepository;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<int> SendAdvanceRemindersAsync(
        DateOnly currentDate,
        CancellationToken cancellationToken = default)
    {
        var settings = await _settingsRepository.GetAllEnabledAsync(cancellationToken);
        var createdNotifications = 0;

        foreach (var setting in settings)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (setting.DaysBeforeDue < 1)
                continue;

            DateOnly targetDueDate;

            try
            {
                targetDueDate = currentDate.AddDays(setting.DaysBeforeDue);
            }
            catch (ArgumentOutOfRangeException)
            {
                _logger.LogWarning(
                    "Invalid advance reminder date for accounting book {AccountingBookId}.",
                    setting.AccountingBookId);
                continue;
            }

            var schedules = await _scheduleRepository.GetSchedulesDueOnDateAsync(
                setting.TenantId,
                setting.CompanyId,
                setting.AccountingBookId,
                targetDueDate,
                cancellationToken);

            if (schedules.Count == 0)
                continue;

            var recipients = await _recipientRepository.GetByAccountingBookAsync(
                setting.TenantId,
                setting.CompanyId,
                setting.AccountingBookId,
                cancellationToken);

            var activeRecipients = recipients.Where(x => x.IsActive).ToList();

            foreach (var schedule in schedules)
            {
                foreach (var recipient in activeRecipients)
                {
                    var request = new CreateNotificationRequest(
                        RecipientUserId: recipient.UserId,
                        Type: NotificationType.Reminder,
                        Channel: NotificationChannel.InApp,
                        Title: "Upcoming maintenance reminder",
                        Message: $"Maintenance schedule '{schedule.ScheduleName}' for asset {schedule.FixedAssetId} is due on {targetDueDate:yyyy-MM-dd}.",
                        ReferenceType: "FixedAssetMaintenanceSchedule",
                        ReferenceId: schedule.Id,
                        DeduplicationKey: $"maintenance-advance-{schedule.Id}-{recipient.UserId}-{targetDueDate:yyyyMMdd}");

                    try
                    {
                        await _notificationService.CreateAsync(
                            setting.TenantId,
                            setting.CompanyId,
                            request,
                            cancellationToken);

                        createdNotifications++;
                    }
                    catch (Accounting.Notifications.Application.Exceptions.DuplicateNotificationException)
                    {
                        // The reminder has already been created for this recipient and due date.
                    }
                }
            }
        }

        _logger.LogInformation(
            "Created {CreatedNotifications} advance maintenance reminders for {CurrentDate}.",
            createdNotifications,
            currentDate);

        return createdNotifications;
    }
}
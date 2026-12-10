using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Domain.Enums;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class InsuranceRenewalReminderService
    : IInsuranceRenewalReminderService
{
    private readonly IFixedAssetInsuranceNotificationSettingsRepository _settingsRepository;
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly INotificationService _notificationService;
    private readonly IUnitOfWork _unitOfWork;

    public InsuranceRenewalReminderService(
        IFixedAssetInsuranceNotificationSettingsRepository settingsRepository,
        IFixedAssetInsurancePolicyRepository policyRepository,
        INotificationService notificationService,
        IUnitOfWork unitOfWork)
    {
        _settingsRepository = settingsRepository;
        _policyRepository = policyRepository;
        _notificationService = notificationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> SendRenewalRemindersAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        var settings = await _settingsRepository.GetByAccountingBookAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        if (settings is null ||
            !settings.RenewalRemindersEnabled ||
            settings.Recipients.Count == 0)
        {
            return 0;
        }

        var reminderDays = new[]
        {
            settings.FirstReminderDays,
            settings.SecondReminderDays,
            settings.ThirdReminderDays
        };

        var reminderDates = reminderDays
            .Select(days => asOfDate.AddDays(days))
            .ToHashSet();

        var policies = await _policyRepository.GetByStatusAsync(
            tenantId,
            companyId,
            accountingBookId,
            InsurancePolicyStatus.Active,
            cancellationToken);

        var matchingPolicies = policies
            .Where(policy => reminderDates.Contains(policy.PolicyEndDate))
            .ToList();

        var createdCount = 0;

        foreach (var policy in matchingPolicies)
        {
            var daysRemaining = policy.PolicyEndDate.DayNumber - asOfDate.DayNumber;

            foreach (var recipient in settings.Recipients)
            {
                var deduplicationKey =
                    $"INSURANCE-RENEWAL:{policy.Id}:{daysRemaining}:{recipient.UserId}";

                try
                {
                    await _notificationService.CreateAsync(
                        tenantId,
                        companyId,
                        new CreateNotificationRequest(
                            recipient.UserId,
                            NotificationType.Reminder,
                            NotificationChannel.InApp,
                            "Insurance policy renewal reminder",
                            $"Insurance policy {policy.PolicyNumber} with {policy.InsurerName} expires in {daysRemaining} days on {policy.PolicyEndDate:yyyy-MM-dd}. Please arrange renewal.",
                            "FixedAssetInsurancePolicy",
                            policy.Id,
                            deduplicationKey),
                        cancellationToken);

                    createdCount++;
                }
                catch (InvalidOperationException)
                {
                    // The reminder was already created for this policy,
                    // reminder interval and recipient.
                }
            }
        }

        return createdCount;
    }
}
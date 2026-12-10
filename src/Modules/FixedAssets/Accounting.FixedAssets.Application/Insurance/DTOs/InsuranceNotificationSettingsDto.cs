namespace Accounting.FixedAssets.Application.Insurance.DTOs;

public sealed record InsuranceNotificationSettingsDto(
    Guid Id,
    Guid AccountingBookId,
    bool RenewalRemindersEnabled,
    int FirstReminderDays,
    int SecondReminderDays,
    int ThirdReminderDays,
    IReadOnlyList<Guid> RecipientUserIds);
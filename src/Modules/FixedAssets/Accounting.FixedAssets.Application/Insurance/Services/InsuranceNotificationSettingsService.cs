using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Insurance.DTOs;
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class InsuranceNotificationSettingsService
    : IInsuranceNotificationSettingsService
{
    private readonly IFixedAssetInsuranceNotificationSettingsRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public InsuranceNotificationSettingsService(
        IFixedAssetInsuranceNotificationSettingsRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<InsuranceNotificationSettingsDto?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetByAccountingBookAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        return settings is null ? null : Map(settings);
    }

    public async Task UpdateAsync(
        Guid tenantId,
        Guid companyId,
        UpdateInsuranceNotificationSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        var recipientIds = request.RecipientUserIds
            .Distinct()
            .ToHashSet();

        if (recipientIds.Contains(Guid.Empty))
            throw new ArgumentException("Recipient user IDs cannot be empty.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var settings = await _repository.GetForUpdateAsync(
                tenantId, companyId, request.AccountingBookId, ct);

            if (settings is null)
            {
                settings = new FixedAssetInsuranceNotificationSettings(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.FirstReminderDays,
                    request.SecondReminderDays,
                    request.ThirdReminderDays);

                await _repository.AddAsync(settings, ct);
            }

            settings.Update(
                request.RenewalRemindersEnabled,
                request.FirstReminderDays,
                request.SecondReminderDays,
                request.ThirdReminderDays);

            var existingRecipients = settings.Recipients
                .Select(x => x.UserId)
                .ToHashSet();

            foreach (var existingUserId in existingRecipients)
            {
                if (!recipientIds.Contains(existingUserId))
                    settings.RemoveRecipient(existingUserId);
            }

            foreach (var recipientId in recipientIds)
            {
                settings.AddRecipient(recipientId);
            }

            await _repository.SaveChangesAsync(ct);
            return settings.Id;
        }, cancellationToken);
    }

    private static InsuranceNotificationSettingsDto Map(
        FixedAssetInsuranceNotificationSettings settings)
    {
        return new InsuranceNotificationSettingsDto(
            settings.Id,
            settings.AccountingBookId,
            settings.RenewalRemindersEnabled,
            settings.FirstReminderDays,
            settings.SecondReminderDays,
            settings.ThirdReminderDays,
            settings.Recipients.Select(x => x.UserId).ToList());
    }
}
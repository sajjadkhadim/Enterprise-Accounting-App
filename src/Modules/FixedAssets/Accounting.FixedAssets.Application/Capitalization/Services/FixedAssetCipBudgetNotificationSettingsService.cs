using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipBudgetNotificationSettingsService
    : IFixedAssetCipBudgetNotificationSettingsService
{
    private readonly IFixedAssetCipBudgetNotificationSettingsRepository _repository;

    public FixedAssetCipBudgetNotificationSettingsService(
        IFixedAssetCipBudgetNotificationSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetCipBudgetNotificationSettingsResponse> GetAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetByCompanyAsync(
            tenantId, companyId, cancellationToken);

        if (settings is null)
        {
            settings = new FixedAssetCipBudgetNotificationSettings(
                tenantId, companyId);

            await _repository.AddAsync(settings, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
        }

        return Map(settings);
    }

    public async Task<FixedAssetCipBudgetNotificationSettingsResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        bool enabled,
        IReadOnlyCollection<Guid> recipientUserIds,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company IDs are required.");

        if (recipientUserIds.Any(x => x == Guid.Empty))
            throw new ArgumentException("Recipient user IDs cannot be empty.");

        var settings = await _repository.GetByCompanyAsync(
            tenantId, companyId, cancellationToken);

        if (settings is null)
        {
            settings = new FixedAssetCipBudgetNotificationSettings(
                tenantId, companyId);

            await _repository.AddAsync(settings, cancellationToken);
        }

        settings.SetEnabled(enabled);

        var requestedRecipients = recipientUserIds.ToHashSet();

        foreach (var existing in settings.Recipients.ToList())
        {
            if (!requestedRecipients.Contains(existing.UserId))
                settings.RemoveRecipient(existing.UserId);
        }

        foreach (var userId in requestedRecipients)
            settings.AddRecipient(userId);

        await _repository.SaveChangesAsync(cancellationToken);

        return Map(settings);
    }

    private static FixedAssetCipBudgetNotificationSettingsResponse Map(
        FixedAssetCipBudgetNotificationSettings settings)
    {
        return new FixedAssetCipBudgetNotificationSettingsResponse(
            settings.Id,
            settings.CompanyId,
            settings.NotificationsEnabled,
            settings.Recipients.Select(x => x.UserId).ToList());
    }
}
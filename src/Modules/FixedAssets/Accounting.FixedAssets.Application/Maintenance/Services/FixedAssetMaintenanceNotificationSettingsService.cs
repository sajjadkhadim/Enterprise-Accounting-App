
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Maintenance.DTOs;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class FixedAssetMaintenanceNotificationSettingsService
    : IFixedAssetMaintenanceNotificationSettingsService
{
    private readonly IFixedAssetMaintenanceNotificationSettingsRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public FixedAssetMaintenanceNotificationSettingsService(
        IFixedAssetMaintenanceNotificationSettingsRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<MaintenanceNotificationSettingsDto?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return settings is null ? null : Map(settings);
    }

    public async Task<MaintenanceNotificationSettingsDto> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        UpdateMaintenanceNotificationSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        FixedAssetMaintenanceNotificationSettings? settings = null;

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            settings = await _repository.GetAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                ct);

            if (settings is null)
            {
                settings = new FixedAssetMaintenanceNotificationSettings(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.IsEnabled,
                    request.DaysBeforeDue);

                await _repository.AddAsync(settings, ct);
            }
            else
            {
                settings.Update(
                    request.IsEnabled,
                    request.DaysBeforeDue);
            }

            await _repository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

        return Map(settings!);
    }

    private static MaintenanceNotificationSettingsDto Map(
        FixedAssetMaintenanceNotificationSettings settings)
    {
        return new MaintenanceNotificationSettingsDto(
            settings.Id,
            settings.AccountingBookId,
            settings.IsEnabled,
            settings.DaysBeforeDue,
            settings.CreatedAtUtc,
            settings.UpdatedAtUtc);
    }
}

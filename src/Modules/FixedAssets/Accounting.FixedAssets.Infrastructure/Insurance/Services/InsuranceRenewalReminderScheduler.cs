
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Services;

public sealed class InsuranceRenewalReminderScheduler
    : IInsuranceRenewalReminderScheduler
{
    private readonly IServiceScopeFactory _scopeFactory;

    public InsuranceRenewalReminderScheduler(
        IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<int> RunDailyAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        int totalNotifications = 0;

        // Read enabled settings using a dedicated scope.
        IReadOnlyList<FixedAssetInsuranceNotificationSettings> settingsList;

        using (var scope = _scopeFactory.CreateScope())
        {
            var repository = scope.ServiceProvider
                .GetRequiredService<IFixedAssetInsuranceNotificationSettingsRepository>();

            settingsList = await repository.GetAllEnabledAsync(cancellationToken);
        }

        // Each tenant gets a fresh scope and tenant context.
        foreach (var settings in settingsList)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var scope = _scopeFactory.CreateScope();

            var tenantAccessor = scope.ServiceProvider
                .GetRequiredService<IBackgroundTenantContextAccessor>();

            tenantAccessor.SetTenant(settings.TenantId);

            var reminderService = scope.ServiceProvider
                .GetRequiredService<IInsuranceRenewalReminderService>();

            var count = await reminderService.SendRenewalRemindersAsync(
                settings.TenantId,
                settings.CompanyId,
                settings.AccountingBookId,
                asOfDate,
                cancellationToken);

            totalNotifications += count;
        }

        return totalNotifications;
    }
}

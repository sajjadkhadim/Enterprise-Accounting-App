using Accounting.FixedAssets.Application.Insurance.DTOs;

namespace Accounting.FixedAssets.Application.Insurance.Interfaces;

public interface IInsuranceNotificationSettingsService
{
    Task<InsuranceNotificationSettingsDto?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Guid tenantId,
        Guid companyId,
        UpdateInsuranceNotificationSettingsRequest request,
        CancellationToken cancellationToken = default);
}
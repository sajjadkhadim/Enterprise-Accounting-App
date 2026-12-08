using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class UpdateFixedAssetDepreciationVarianceSettingsService
{
    private readonly IFixedAssetDepreciationVarianceSettingsRepository _repository;

    public UpdateFixedAssetDepreciationVarianceSettingsService(
        IFixedAssetDepreciationVarianceSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDepreciationVarianceSettingsResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        UpdateFixedAssetDepreciationVarianceSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        ArgumentNullException.ThrowIfNull(request);

        var settings = await _repository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null)
        {
            settings = new FixedAssetDepreciationVarianceSettings(
                tenantId,
                companyId,
                accountingBookId,
                request.WarningThresholdPercentage,
                request.CriticalThresholdPercentage,
                request.WarningThresholdAmount,
                request.CriticalThresholdAmount);

            await _repository.AddAsync(settings, cancellationToken);
        }
        else
        {
            settings.UpdateThresholds(
                request.WarningThresholdPercentage,
                request.CriticalThresholdPercentage,
                request.WarningThresholdAmount,
                request.CriticalThresholdAmount);
        }

        await _repository.SaveChangesAsync(cancellationToken);

        return new FixedAssetDepreciationVarianceSettingsResponse(
            settings.CompanyId,
            settings.AccountingBookId,
            settings.WarningThresholdPercentage,
            settings.CriticalThresholdPercentage,
            settings.WarningThresholdAmount,
            settings.CriticalThresholdAmount,
            settings.CreatedAtUtc,
            settings.UpdatedAtUtc);
    }
}
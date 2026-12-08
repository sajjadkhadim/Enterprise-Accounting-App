using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class GetFixedAssetDepreciationVarianceSettingsService
{
    private readonly IFixedAssetDepreciationVarianceSettingsRepository _repository;

    public GetFixedAssetDepreciationVarianceSettingsService(
        IFixedAssetDepreciationVarianceSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDepreciationVarianceSettingsResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        var settings = await _repository.GetByCompanyAndBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null)
        {
            throw new KeyNotFoundException(
                "Depreciation variance settings have not been configured for this accounting book.");
        }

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
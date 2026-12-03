using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class GetAssetRevaluationSettingsService
{
    private readonly IAssetRevaluationSettingsRepository _settingsRepository;

    public GetAssetRevaluationSettingsService(
        IAssetRevaluationSettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task<AssetRevaluationSettingsResponse?> ExecuteAsync(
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
                "Tenant, company, and accounting book IDs are required.");
        }

        var settings =
            await _settingsRepository.GetByCompanyAndBookAsync(
                tenantId,
                companyId,
                accountingBookId,
                cancellationToken);

        if (settings is null)
            return null;

        return new AssetRevaluationSettingsResponse(
            settings.Id,
            settings.CompanyId,
            settings.AccountingBookId,
            settings.RevaluationSurplusAccountId,
            settings.RevaluationDeficitAccountId,
            settings.ImpairmentLossAccountId,
            settings.ImpairmentReversalAccountId,
            settings.IsActive,
            settings.CreatedAtUtc,
            settings.UpdatedAtUtc);
    }
}
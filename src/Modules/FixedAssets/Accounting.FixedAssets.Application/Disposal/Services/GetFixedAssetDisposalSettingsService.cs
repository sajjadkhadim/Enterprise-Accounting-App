
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class GetFixedAssetDisposalSettingsService
{
    private readonly IFixedAssetDisposalSettingsRepository _settingsRepository;

    public GetFixedAssetDisposalSettingsService(
        IFixedAssetDisposalSettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task<FixedAssetDisposalSettingsResponse?> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var settings = await _settingsRepository.GetByCompanyAndBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null)
            return null;

        return new FixedAssetDisposalSettingsResponse(
            settings.Id,
            settings.CompanyId,
            settings.AccountingBookId,
            settings.DisposalProceedsAccountId,
            settings.GainOnDisposalAccountId,
            settings.LossOnDisposalAccountId,
            settings.IsActive,
            settings.CreatedAtUtc,
            settings.UpdatedAtUtc);
    }
}

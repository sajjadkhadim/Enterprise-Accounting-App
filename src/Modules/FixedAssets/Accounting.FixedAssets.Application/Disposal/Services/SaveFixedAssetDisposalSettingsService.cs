
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Application.Disposal.Interfaces;
using Accounting.FixedAssets.Domain.Disposal.Entities;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class SaveFixedAssetDisposalSettingsService
{
    private readonly IFixedAssetDisposalSettingsRepository _settingsRepository;
    private readonly IFixedAssetDisposalAccountValidator _accountValidator;

    public SaveFixedAssetDisposalSettingsService(
        IFixedAssetDisposalSettingsRepository settingsRepository,
        IFixedAssetDisposalAccountValidator accountValidator)
    {
        _settingsRepository = settingsRepository;
        _accountValidator = accountValidator;
    }

    public async Task<FixedAssetDisposalSettingsResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        UpdateFixedAssetDisposalSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        await _accountValidator.ValidateAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.DisposalProceedsAccountId,
            request.GainOnDisposalAccountId,
            request.LossOnDisposalAccountId,
            cancellationToken);

        var settings = await _settingsRepository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null)
        {
            settings = new FixedAssetDisposalSettings(
                tenantId,
                companyId,
                accountingBookId,
                request.DisposalProceedsAccountId,
                request.GainOnDisposalAccountId,
                request.LossOnDisposalAccountId);

            await _settingsRepository.AddAsync(settings, cancellationToken);
        }
        else
        {
            settings.UpdateAccounts(
                request.DisposalProceedsAccountId,
                request.GainOnDisposalAccountId,
                request.LossOnDisposalAccountId);

            settings.Activate();
        }

        await _settingsRepository.SaveChangesAsync(cancellationToken);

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

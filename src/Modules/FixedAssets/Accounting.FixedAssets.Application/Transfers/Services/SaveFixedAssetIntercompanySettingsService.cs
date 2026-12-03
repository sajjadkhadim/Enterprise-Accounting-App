
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class SaveFixedAssetIntercompanySettingsService
{
    private readonly IFixedAssetIntercompanySettingsRepository _repository;

    public SaveFixedAssetIntercompanySettingsService(
        IFixedAssetIntercompanySettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetIntercompanySettingsResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetIntercompanySettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetByCompanyAndBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null)
        {
            settings = new FixedAssetIntercompanySettings(
                tenantId,
                companyId,
                accountingBookId,
                request.DueFromAccountId,
                request.DueToAccountId);

            await _repository.AddAsync(settings, cancellationToken);
        }
        else
        {
            settings.UpdateAccounts(
                request.DueFromAccountId,
                request.DueToAccountId);

            settings.Activate();
        }

        await _repository.SaveChangesAsync(cancellationToken);

        return new FixedAssetIntercompanySettingsResponse(
            settings.Id,
            settings.CompanyId,
            settings.AccountingBookId,
            settings.DueFromAccountId,
            settings.DueToAccountId,
            settings.IsActive,
            settings.CreatedAtUtc,
            settings.UpdatedAtUtc);
    }
}

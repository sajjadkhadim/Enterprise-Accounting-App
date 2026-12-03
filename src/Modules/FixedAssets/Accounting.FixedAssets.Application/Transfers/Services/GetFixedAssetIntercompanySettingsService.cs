
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class GetFixedAssetIntercompanySettingsService
{
    private readonly IFixedAssetIntercompanySettingsRepository _repository;

    public GetFixedAssetIntercompanySettingsService(
        IFixedAssetIntercompanySettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetIntercompanySettingsResponse?> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetByCompanyAndBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (settings is null)
            return null;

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

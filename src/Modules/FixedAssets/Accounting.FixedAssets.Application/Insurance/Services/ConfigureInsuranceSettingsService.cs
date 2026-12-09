
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class ConfigureInsuranceSettingsService
{
    private readonly IFixedAssetInsuranceSettingsRepository _settingsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ConfigureInsuranceSettingsService(
        IFixedAssetInsuranceSettingsRepository settingsRepository,
        IUnitOfWork unitOfWork)
    {
        _settingsRepository = settingsRepository;
        _unitOfWork = unitOfWork;
    }

    public Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? insuranceRecoveryAccountId,
        Guid? insuranceReceivableAccountId,
        Guid? insurancePremiumExpenseAccountId,
        CancellationToken cancellationToken = default)
    {
        return _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var settings = await _settingsRepository.GetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                ct);

            if (settings is null)
            {
                settings = new FixedAssetInsuranceSettings(
                    tenantId,
                    companyId,
                    accountingBookId,
                    insuranceRecoveryAccountId,
                    insuranceReceivableAccountId,
                    insurancePremiumExpenseAccountId);

                await _settingsRepository.AddAsync(settings, ct);
            }
            else
            {
                settings.UpdateAccounts(
                    insuranceRecoveryAccountId,
                    insuranceReceivableAccountId,
                    insurancePremiumExpenseAccountId);
            }

            await _settingsRepository.SaveChangesAsync(ct);

            return true;
        }, cancellationToken);
    }
}

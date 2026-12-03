using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Application.Revaluations.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class UpdateAssetRevaluationSettingsService
{
    private readonly IAssetRevaluationSettingsRepository _settingsRepository;
    private readonly IAssetRevaluationAccountValidator _accountValidator;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAssetRevaluationSettingsService(
        IAssetRevaluationSettingsRepository settingsRepository,
        IAssetRevaluationAccountValidator accountValidator,
        IUnitOfWork unitOfWork)
    {
        _settingsRepository = settingsRepository;
        _accountValidator = accountValidator;
        _unitOfWork = unitOfWork;
    }

    public async Task<AssetRevaluationSettingsResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        UpdateAssetRevaluationSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book IDs are required.");
        }

        ValidateAccountIds(request);

        var accountIds = new[]
        {
            request.RevaluationSurplusAccountId,
            request.RevaluationDeficitAccountId,
            request.ImpairmentLossAccountId,
            request.ImpairmentReversalAccountId
        };

        foreach (var accountId in accountIds)
        {
            await _accountValidator.ValidateAsync(
                tenantId,
                companyId,
                accountingBookId,
                accountId,
                cancellationToken);
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var settings =
                    await _settingsRepository.GetForUpdateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        ct);

                if (settings is null)
                {
                    settings = new AssetRevaluationSettings(
                        tenantId,
                        companyId,
                        accountingBookId,
                        request.RevaluationSurplusAccountId,
                        request.RevaluationDeficitAccountId,
                        request.ImpairmentLossAccountId,
                        request.ImpairmentReversalAccountId);

                    await _settingsRepository.AddAsync(settings, ct);
                }
                else
                {
                    settings.UpdateAccounts(
                        request.RevaluationSurplusAccountId,
                        request.RevaluationDeficitAccountId,
                        request.ImpairmentLossAccountId,
                        request.ImpairmentReversalAccountId);
                }

                await _settingsRepository.SaveChangesAsync(ct);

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
            },
            cancellationToken);
    }

    private static void ValidateAccountIds(
        UpdateAssetRevaluationSettingsRequest request)
    {
        var accountIds = new[]
        {
            request.RevaluationSurplusAccountId,
            request.RevaluationDeficitAccountId,
            request.ImpairmentLossAccountId,
            request.ImpairmentReversalAccountId
        };

        if (accountIds.Any(x => x == Guid.Empty))
        {
            throw new ArgumentException(
                "All four general ledger account IDs are required.");
        }

        if (accountIds.Distinct().Count() != accountIds.Length)
        {
            throw new ArgumentException(
                "Each revaluation setting must use a different account.");
        }
    }
}
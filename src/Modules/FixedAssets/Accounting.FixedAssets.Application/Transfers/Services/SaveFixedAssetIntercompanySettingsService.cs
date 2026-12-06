
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Exceptions;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class SaveFixedAssetIntercompanySettingsService
{
    private readonly IFixedAssetIntercompanySettingsRepository _repository;
    private readonly IJournalAccountValidator _journalAccountValidator;

    public SaveFixedAssetIntercompanySettingsService(
        IFixedAssetIntercompanySettingsRepository repository,
        IJournalAccountValidator journalAccountValidator)
    {
        _repository = repository;
        _journalAccountValidator = journalAccountValidator;
    }

    public async Task<FixedAssetIntercompanySettingsResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetIntercompanySettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (request.DueFromAccountId == Guid.Empty ||
            request.DueToAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Both intercompany accounts are required.");
        }

        if (request.DueFromAccountId == request.DueToAccountId)
        {
            throw new ArgumentException(
                "Due-from and due-to accounts must be different.");
        }

        await ValidateAccountTypeAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.DueFromAccountId,
            AccountType.Asset,
            "Due From account",
            cancellationToken);

        await ValidateAccountTypeAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.DueToAccountId,
            AccountType.Liability,
            "Due To account",
            cancellationToken);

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

    private async Task ValidateAccountTypeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        AccountType expectedType,
        string description,
        CancellationToken cancellationToken)
    {
        var isValid = await _journalAccountValidator
            .IsValidPostingAccountOfTypeAsync(
                tenantId,
                companyId,
                accountingBookId,
                accountId,
                expectedType,
                cancellationToken);

        if (!isValid)
        {
            throw new InvalidOperationException(
                $"{description} must be an active posting account " +
                $"of type {expectedType} in the selected accounting book.");
        }
    }
}

public sealed class FixedAssetIntercompanySettingsConcurrencyException
    : Exception
{
    public FixedAssetIntercompanySettingsConcurrencyException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}

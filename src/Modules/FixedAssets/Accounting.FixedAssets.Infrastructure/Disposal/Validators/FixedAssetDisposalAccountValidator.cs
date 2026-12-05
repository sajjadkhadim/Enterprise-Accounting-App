
using Accounting.FixedAssets.Application.Disposal.Interfaces;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Infrastructure.Disposal.Validators;

public sealed class FixedAssetDisposalAccountValidator
    : IFixedAssetDisposalAccountValidator
{
    private readonly IJournalAccountValidator _journalAccountValidator;

    public FixedAssetDisposalAccountValidator(
        IJournalAccountValidator journalAccountValidator)
    {
        _journalAccountValidator = journalAccountValidator;
    }

    public async Task ValidateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid disposalProceedsAccountId,
        Guid gainOnDisposalAccountId,
        Guid lossOnDisposalAccountId,
        CancellationToken cancellationToken = default)
    {
        var accountIds = new[]
        {
            disposalProceedsAccountId,
            gainOnDisposalAccountId,
            lossOnDisposalAccountId
        };

        if (accountIds.Distinct().Count() != accountIds.Length)
            throw new InvalidOperationException(
                "Disposal accounts must be different.");

        foreach (var accountId in accountIds)
        {
            var isValid = await _journalAccountValidator
                .IsValidPostingAccountAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    accountId,
                    cancellationToken);

            if (!isValid)
                throw new InvalidOperationException(
                    $"Account {accountId} is not a valid posting account for this accounting book.");
        }
    }
}

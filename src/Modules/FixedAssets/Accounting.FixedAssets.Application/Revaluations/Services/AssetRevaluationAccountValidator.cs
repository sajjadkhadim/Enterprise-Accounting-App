using Accounting.FixedAssets.Application.Revaluations.Interfaces;
using Accounting.GeneralLedger.Domain.Common.Interfaces;

namespace Accounting.FixedAssets.Infrastructure.Revaluations.Services;

public sealed class AssetRevaluationAccountValidator
    : IAssetRevaluationAccountValidator
{
    private readonly IJournalAccountValidator _journalAccountValidator;

    public AssetRevaluationAccountValidator(
        IJournalAccountValidator journalAccountValidator)
    {
        _journalAccountValidator = journalAccountValidator;
    }

    public async Task ValidateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            accountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and account IDs are required.");
        }

        var isValid =
            await _journalAccountValidator.IsValidPostingAccountAsync(
                tenantId,
                companyId,
                accountingBookId,
                accountId,
                cancellationToken);

        if (!isValid)
        {
            throw new InvalidOperationException(
                $"Account '{accountId}' is not a valid posting account " +
                "for the specified company and accounting book.");
        }
    }
}
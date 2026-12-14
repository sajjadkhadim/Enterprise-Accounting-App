
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Impairment.Entities;

public sealed class FixedAssetImpairmentAccounts : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid ImpairmentLossAccountId { get; private set; }
    public Guid AccumulatedImpairmentAccountId { get; private set; }
    public Guid ImpairmentReversalAccountId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private FixedAssetImpairmentAccounts() { }

    public FixedAssetImpairmentAccounts(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentLossAccountId,
        Guid accumulatedImpairmentAccountId,
        Guid impairmentReversalAccountId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.", nameof(accountingBookId));

        if (impairmentLossAccountId == Guid.Empty)
            throw new ArgumentException("Impairment loss account is required.", nameof(impairmentLossAccountId));

        if (accumulatedImpairmentAccountId == Guid.Empty)
            throw new ArgumentException("Accumulated impairment account is required.", nameof(accumulatedImpairmentAccountId));

        if (impairmentReversalAccountId == Guid.Empty)
            throw new ArgumentException("Impairment reversal account is required.", nameof(impairmentReversalAccountId));

        if (impairmentLossAccountId == accumulatedImpairmentAccountId ||
            impairmentLossAccountId == impairmentReversalAccountId ||
            accumulatedImpairmentAccountId == impairmentReversalAccountId)
        {
            throw new ArgumentException("Impairment accounts must be different.");
        }

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        ImpairmentLossAccountId = impairmentLossAccountId;
        AccumulatedImpairmentAccountId = accumulatedImpairmentAccountId;
        ImpairmentReversalAccountId = impairmentReversalAccountId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAccounts(
        Guid impairmentLossAccountId,
        Guid accumulatedImpairmentAccountId,
        Guid impairmentReversalAccountId)
    {
        if (impairmentLossAccountId == Guid.Empty ||
            accumulatedImpairmentAccountId == Guid.Empty ||
            impairmentReversalAccountId == Guid.Empty)
        {
            throw new ArgumentException("All impairment accounts are required.");
        }

        if (impairmentLossAccountId == accumulatedImpairmentAccountId ||
            impairmentLossAccountId == impairmentReversalAccountId ||
            accumulatedImpairmentAccountId == impairmentReversalAccountId)
        {
            throw new ArgumentException("Impairment accounts must be different.");
        }

        ImpairmentLossAccountId = impairmentLossAccountId;
        AccumulatedImpairmentAccountId = accumulatedImpairmentAccountId;
        ImpairmentReversalAccountId = impairmentReversalAccountId;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}

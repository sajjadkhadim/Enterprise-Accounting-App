using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Revaluations.Entities;

public sealed class AssetRevaluationSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid RevaluationSurplusAccountId { get; private set; }
    public Guid RevaluationDeficitAccountId { get; private set; }
    public Guid ImpairmentLossAccountId { get; private set; }
    public Guid ImpairmentReversalAccountId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private AssetRevaluationSettings()
    {
    }

    public AssetRevaluationSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationSurplusAccountId,
        Guid revaluationDeficitAccountId,
        Guid impairmentLossAccountId,
        Guid impairmentReversalAccountId)
        : base(tenantId)
    {
        ValidateIdentifiers(
            companyId,
            accountingBookId,
            revaluationSurplusAccountId,
            revaluationDeficitAccountId,
            impairmentLossAccountId,
            impairmentReversalAccountId);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;

        RevaluationSurplusAccountId = revaluationSurplusAccountId;
        RevaluationDeficitAccountId = revaluationDeficitAccountId;
        ImpairmentLossAccountId = impairmentLossAccountId;
        ImpairmentReversalAccountId = impairmentReversalAccountId;

        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAccounts(
        Guid revaluationSurplusAccountId,
        Guid revaluationDeficitAccountId,
        Guid impairmentLossAccountId,
        Guid impairmentReversalAccountId)
    {
        ValidateIdentifiers(
            CompanyId,
            AccountingBookId,
            revaluationSurplusAccountId,
            revaluationDeficitAccountId,
            impairmentLossAccountId,
            impairmentReversalAccountId);

        RevaluationSurplusAccountId = revaluationSurplusAccountId;
        RevaluationDeficitAccountId = revaluationDeficitAccountId;
        ImpairmentLossAccountId = impairmentLossAccountId;
        ImpairmentReversalAccountId = impairmentReversalAccountId;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ValidateIdentifiers(
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationSurplusAccountId,
        Guid revaluationDeficitAccountId,
        Guid impairmentLossAccountId,
        Guid impairmentReversalAccountId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (revaluationSurplusAccountId == Guid.Empty ||
            revaluationDeficitAccountId == Guid.Empty ||
            impairmentLossAccountId == Guid.Empty ||
            impairmentReversalAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "All revaluation accounting accounts are required.");
        }
    }
}
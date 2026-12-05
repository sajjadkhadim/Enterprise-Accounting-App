
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Disposal.Entities;

public sealed class FixedAssetDisposalSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid DisposalProceedsAccountId { get; private set; }
    public Guid GainOnDisposalAccountId { get; private set; }
    public Guid LossOnDisposalAccountId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private FixedAssetDisposalSettings()
    {
    }

    public FixedAssetDisposalSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid disposalProceedsAccountId,
        Guid gainOnDisposalAccountId,
        Guid lossOnDisposalAccountId)
        : base(tenantId)
    {
        ValidateIdentifiers(
            companyId,
            accountingBookId,
            disposalProceedsAccountId,
            gainOnDisposalAccountId,
            lossOnDisposalAccountId);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        DisposalProceedsAccountId = disposalProceedsAccountId;
        GainOnDisposalAccountId = gainOnDisposalAccountId;
        LossOnDisposalAccountId = lossOnDisposalAccountId;

        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAccounts(
        Guid disposalProceedsAccountId,
        Guid gainOnDisposalAccountId,
        Guid lossOnDisposalAccountId)
    {
        ValidateIdentifiers(
            CompanyId,
            AccountingBookId,
            disposalProceedsAccountId,
            gainOnDisposalAccountId,
            lossOnDisposalAccountId);

        DisposalProceedsAccountId = disposalProceedsAccountId;
        GainOnDisposalAccountId = gainOnDisposalAccountId;
        LossOnDisposalAccountId = lossOnDisposalAccountId;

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
        Guid disposalProceedsAccountId,
        Guid gainOnDisposalAccountId,
        Guid lossOnDisposalAccountId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (disposalProceedsAccountId == Guid.Empty ||
            gainOnDisposalAccountId == Guid.Empty ||
            lossOnDisposalAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "All disposal accounting accounts are required.");
        }
    }
}

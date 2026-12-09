
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid? InsuranceRecoveryAccountId { get; private set; }
    public Guid? InsuranceReceivableAccountId { get; private set; }
    public Guid? InsurancePremiumExpenseAccountId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private FixedAssetInsuranceSettings() { }

    public FixedAssetInsuranceSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? insuranceRecoveryAccountId = null,
        Guid? insuranceReceivableAccountId = null,
        Guid? insurancePremiumExpenseAccountId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID cannot be empty.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID cannot be empty.", nameof(accountingBookId));

        CompanyId = companyId;
        AccountingBookId = accountingBookId;

        UpdateAccounts(
            insuranceRecoveryAccountId,
            insuranceReceivableAccountId,
            insurancePremiumExpenseAccountId);

        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void UpdateAccounts(
        Guid? insuranceRecoveryAccountId,
        Guid? insuranceReceivableAccountId,
        Guid? insurancePremiumExpenseAccountId)
    {
        ValidateAccountId(insuranceRecoveryAccountId, nameof(insuranceRecoveryAccountId));
        ValidateAccountId(insuranceReceivableAccountId, nameof(insuranceReceivableAccountId));
        ValidateAccountId(insurancePremiumExpenseAccountId, nameof(insurancePremiumExpenseAccountId));

        InsuranceRecoveryAccountId = insuranceRecoveryAccountId;
        InsuranceReceivableAccountId = insuranceReceivableAccountId;
        InsurancePremiumExpenseAccountId = insurancePremiumExpenseAccountId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ValidateAccountId(Guid? accountId, string parameterName)
    {
        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID cannot be an empty GUID.", parameterName);
    }
}

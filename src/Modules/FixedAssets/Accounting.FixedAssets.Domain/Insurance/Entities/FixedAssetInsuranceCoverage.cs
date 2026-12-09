
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceCoverage : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid InsurancePolicyId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public decimal InsuredValue { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private FixedAssetInsuranceCoverage()
    {
    }

    public FixedAssetInsuranceCoverage(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid insurancePolicyId,
        Guid fixedAssetId,
        decimal insuredValue)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID cannot be empty.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID cannot be empty.");

        if (insurancePolicyId == Guid.Empty)
            throw new ArgumentException("Insurance policy ID cannot be empty.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID cannot be empty.");

        if (insuredValue <= 0)
            throw new ArgumentException("Insured value must be greater than zero.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InsurancePolicyId = insurancePolicyId;
        FixedAssetId = fixedAssetId;
        InsuredValue = decimal.Round(insuredValue, 2);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateInsuredValue(decimal insuredValue)
    {
        if (insuredValue <= 0)
            throw new ArgumentException("Insured value must be greater than zero.");

        InsuredValue = decimal.Round(insuredValue, 2);
    }
}

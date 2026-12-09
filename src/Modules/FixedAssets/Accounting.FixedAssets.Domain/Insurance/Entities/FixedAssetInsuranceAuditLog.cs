
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceAuditLog : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid? InsurancePolicyId { get; private set; }
    public Guid? InsuranceCoverageId { get; private set; }
    public Guid? InsuranceClaimId { get; private set; }

    public InsuranceAuditAction Action { get; private set; }

    public string? PreviousValue { get; private set; }
    public string? NewValue { get; private set; }
    public string? Description { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    private FixedAssetInsuranceAuditLog()
    {
    }

    public FixedAssetInsuranceAuditLog(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? insurancePolicyId,
        Guid? insuranceCoverageId,
        Guid? insuranceClaimId,
        InsuranceAuditAction action,
        string? previousValue,
        string? newValue,
        string? description,
        Guid performedByUserId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty || accountingBookId == Guid.Empty)
            throw new ArgumentException("Company and accounting book IDs are required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performed by user ID is required.");

        if (!Enum.IsDefined(action))
            throw new ArgumentException("Invalid insurance audit action.");

        if (insurancePolicyId == Guid.Empty ||
            insuranceCoverageId == Guid.Empty ||
            insuranceClaimId == Guid.Empty)
            throw new ArgumentException("Audit reference IDs cannot be empty.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InsurancePolicyId = insurancePolicyId;
        InsuranceCoverageId = insuranceCoverageId;
        InsuranceClaimId = insuranceClaimId;
        Action = action;

        PreviousValue = NormalizeOptional(previousValue, 4000);
        NewValue = NormalizeOptional(newValue, 4000);
        Description = NormalizeOptional(description, 1000);

        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
    }

    private static string? NormalizeOptional(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException($"Value cannot exceed {maxLength} characters.");

        return value;
    }
}

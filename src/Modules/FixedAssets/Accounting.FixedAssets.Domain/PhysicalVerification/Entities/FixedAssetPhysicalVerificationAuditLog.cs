using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Domain.PhysicalVerification.Entities;

public sealed class FixedAssetPhysicalVerificationAuditLog : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid VerificationId { get; private set; }
    public Guid? VerificationItemId { get; private set; }

    public PhysicalVerificationAuditAction Action { get; private set; }

    public string? PreviousValue { get; private set; }
    public string? NewValue { get; private set; }
    public string? Description { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    private FixedAssetPhysicalVerificationAuditLog()
    {
    }

    public FixedAssetPhysicalVerificationAuditLog(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        Guid? verificationItemId,
        PhysicalVerificationAuditAction action,
        string? previousValue,
        string? newValue,
        string? description,
        Guid performedByUserId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            verificationId == Guid.Empty ||
            performedByUserId == Guid.Empty)
        {
            throw new ArgumentException("Required audit identifiers are missing.");
        }

        if (!Enum.IsDefined(action))
            throw new ArgumentException("Invalid audit action.");

        if (verificationItemId == Guid.Empty)
            throw new ArgumentException("Verification item ID cannot be empty.");

        if (previousValue?.Length > 4000 ||
            newValue?.Length > 4000 ||
            description?.Length > 1000)
        {
            throw new ArgumentException("Audit values exceed the allowed length.");
        }

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        VerificationId = verificationId;
        VerificationItemId = verificationItemId;
        Action = action;
        PreviousValue = previousValue;
        NewValue = newValue;
        Description = description;
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
    }
}
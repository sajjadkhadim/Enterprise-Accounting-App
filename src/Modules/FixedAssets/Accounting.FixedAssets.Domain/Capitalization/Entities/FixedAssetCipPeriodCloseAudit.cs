
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public sealed class FixedAssetCipPeriodCloseAudit : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid PeriodCloseId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    public string? Comments { get; private set; }

    private FixedAssetCipPeriodCloseAudit() { }

    public FixedAssetCipPeriodCloseAudit(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        string action,
        Guid performedByUserId,
        string? comments = null)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            periodCloseId == Guid.Empty ||
            performedByUserId == Guid.Empty)
        {
            throw new ArgumentException("Required audit identifiers cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Audit action is required.");

        CompanyId = companyId;
        PeriodCloseId = periodCloseId;
        Action = action.Trim();
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
        Comments = string.IsNullOrWhiteSpace(comments)
            ? null
            : comments.Trim();
    }
}
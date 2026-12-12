
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Domain.Retirement.Entities;

public sealed class FixedAssetRetirementHistory : TenantEntity
{
    private FixedAssetRetirementHistory()
    {
    }

    public FixedAssetRetirementHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid retirementId,
        AssetRetirementStatus status,
        string action,
        Guid performedByUserId,
        string? notes = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            retirementId == Guid.Empty ||
            performedByUserId == Guid.Empty)
        {
            throw new ArgumentException("Required identifiers cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("An audit action is required.");

        if (action.Length > 100)
            throw new ArgumentException("Audit action cannot exceed 100 characters.");

        if (notes?.Length > 1000)
            throw new ArgumentException("Audit notes cannot exceed 1000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        RetirementId = retirementId;
        Status = status;
        Action = action.Trim();
        PerformedByUserId = performedByUserId;
        Notes = notes?.Trim();
        PerformedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid RetirementId { get; private set; }
    public AssetRetirementStatus Status { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public Guid PerformedByUserId { get; private set; }
    public string? Notes { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }
}

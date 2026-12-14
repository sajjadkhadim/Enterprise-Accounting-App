
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Impairment.Enums;

namespace Accounting.FixedAssets.Domain.Impairment.Entities;

public sealed class FixedAssetImpairmentHistory : TenantEntity
{
    private FixedAssetImpairmentHistory() { }

    public FixedAssetImpairmentHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        AssetImpairmentStatus status,
        string action,
        Guid performedByUserId,
        string? notes)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            impairmentId == Guid.Empty ||
            performedByUserId == Guid.Empty)
            throw new ArgumentException("Required identifiers cannot be empty.");

        if (string.IsNullOrWhiteSpace(action) || action.Trim().Length > 100)
            throw new ArgumentException("Action is required and cannot exceed 100 characters.");

        if (notes?.Length > 1000)
            throw new ArgumentException("Notes cannot exceed 1000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        ImpairmentId = impairmentId;
        Status = status;
        Action = action.Trim();
        PerformedByUserId = performedByUserId;
        Notes = notes?.Trim();
        PerformedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid ImpairmentId { get; private set; }
    public AssetImpairmentStatus Status { get; private set; }
    public string Action { get; private set; } = null!;
    public Guid PerformedByUserId { get; private set; }
    public string? Notes { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }
}

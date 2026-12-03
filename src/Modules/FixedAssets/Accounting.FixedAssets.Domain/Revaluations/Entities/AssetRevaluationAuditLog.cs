using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;

namespace Accounting.FixedAssets.Domain.Revaluations.Entities;

public sealed class AssetRevaluationAuditLog : TenantEntity
{
    public Guid RevaluationId { get; private set; }
    public AssetRevaluationAuditAction Action { get; private set; }
    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }
    public string? Reason { get; private set; }

    public decimal? PreviousCarryingValue { get; private set; }
    public decimal? NewCarryingValue { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    private AssetRevaluationAuditLog()
    {
    }

    public AssetRevaluationAuditLog(
        Guid tenantId,
        Guid revaluationId,
        AssetRevaluationAuditAction action,
        Guid performedByUserId,
        string? reason = null,
        decimal? previousCarryingValue = null,
        decimal? newCarryingValue = null,
        Guid? journalEntryId = null)
        : base(tenantId)
    {
        if (revaluationId == Guid.Empty)
            throw new ArgumentException("Revaluation ID is required.");

        if (!Enum.IsDefined(action))
            throw new ArgumentException("Invalid audit action.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performed by user ID is required.");

        if (reason?.Trim().Length > 1000)
            throw new ArgumentException("Reason cannot exceed 1000 characters.");

        if (previousCarryingValue < 0)
            throw new ArgumentOutOfRangeException(nameof(previousCarryingValue));

        if (newCarryingValue < 0)
            throw new ArgumentOutOfRangeException(nameof(newCarryingValue));

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID cannot be empty.");

        RevaluationId = revaluationId;
        Action = action;
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;

        Reason = string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();

        PreviousCarryingValue = previousCarryingValue.HasValue
            ? Math.Round(previousCarryingValue.Value, 2)
            : null;

        NewCarryingValue = newCarryingValue.HasValue
            ? Math.Round(newCarryingValue.Value, 2)
            : null;

        JournalEntryId = journalEntryId;
    }
}
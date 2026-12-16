namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipBudgetAlertResponse(
    Guid Id,
    Guid CipProjectId,
    string AlertType,
    decimal ApprovedBudget,
    decimal AccumulatedCost,
    decimal UtilizationPercentage,
    DateTime CreatedAtUtc,
    bool IsAcknowledged,
    Guid? AcknowledgedByUserId,
    DateTime? AcknowledgedAtUtc,
    string Severity,
    int EscalationLevel,
    DateTime? LastEscalatedAtUtc,
    bool IsResolved,
    Guid? ResolvedByUserId,
    DateTime? ResolvedAtUtc);
namespace Accounting.FixedAssets.Application.Reconciliation.DTOs;

public sealed record FixedAssetGlReconciliationQuery(
    DateOnly AsOfDate,
    Guid? CategoryId = null);
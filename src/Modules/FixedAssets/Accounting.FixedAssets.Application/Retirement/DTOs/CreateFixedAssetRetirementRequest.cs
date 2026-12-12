using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Application.Retirement.DTOs;

public sealed record CreateFixedAssetRetirementRequest(
    Guid FixedAssetId,
    AssetRetirementReason Reason,
    DateOnly RetirementDate,
    string Description,
    decimal DecommissioningCost,
    string CurrencyCode,
    string? EvidenceReference,
    string? EvidenceFileName);
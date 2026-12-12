using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Application.Retirement.DTOs;

public sealed record UpdateFixedAssetRetirementRequest(
    AssetRetirementReason Reason,
    DateOnly RetirementDate,
    string Description,
    decimal DecommissioningCost,
    string? EvidenceReference,
    string? EvidenceFileName);
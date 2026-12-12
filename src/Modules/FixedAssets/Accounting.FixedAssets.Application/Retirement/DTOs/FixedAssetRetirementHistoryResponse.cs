using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Application.Retirement.DTOs;

public sealed record FixedAssetRetirementHistoryResponse(
    Guid Id,
    Guid RetirementId,
    AssetRetirementStatus Status,
    string Action,
    Guid PerformedByUserId,
    string? Notes,
    DateTime PerformedAtUtc);
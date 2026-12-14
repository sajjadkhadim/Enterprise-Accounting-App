
using Accounting.FixedAssets.Domain.Impairment.Enums;

namespace Accounting.FixedAssets.Application.Impairment.DTOs;

public sealed record CreateFixedAssetImpairmentRequest(
    Guid FixedAssetId,
    AssetImpairmentType ImpairmentType,
    DateOnly AssessmentDate,
    decimal CarryingAmountBefore,
    decimal RecoverableAmount,
    string CurrencyCode,
    string? Description);

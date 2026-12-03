
namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record RejectAssetRevaluationRequest
{
    public string RejectionReason { get; init; } = string.Empty;
}

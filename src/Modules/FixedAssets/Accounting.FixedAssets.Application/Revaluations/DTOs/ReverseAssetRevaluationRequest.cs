namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record ReverseAssetRevaluationRequest
{
    public DateOnly ReversalDate { get; init; }

    public string Reason { get; init; } = string.Empty;
}
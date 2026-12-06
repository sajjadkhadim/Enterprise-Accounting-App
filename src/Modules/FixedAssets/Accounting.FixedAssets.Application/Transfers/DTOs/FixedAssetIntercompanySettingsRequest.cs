
using System.ComponentModel.DataAnnotations;
using Accounting.FixedAssets.Application.Validation;

namespace Accounting.FixedAssets.Application.Transfers.DTOs;

public sealed record FixedAssetIntercompanySettingsRequest(
    [property: Required]
    [property: NotEmptyGuid]
    Guid DueFromAccountId,

    [property: Required]
    [property: NotEmptyGuid]
    Guid DueToAccountId) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (DueFromAccountId != Guid.Empty &&
            DueFromAccountId == DueToAccountId)
        {
            yield return new ValidationResult(
                "Due-from and due-to accounts must be different.",
                [
                    nameof(DueFromAccountId),
                    nameof(DueToAccountId)
                ]);
        }
    }
}

using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Domain.PhysicalVerification.Entities;

public sealed class FixedAssetPhysicalVerificationItem : TenantEntity
{
    public Guid VerificationId { get; private set; }
    public Guid? FixedAssetId { get; private set; }

    public string AssetCode { get; private set; } = string.Empty;
    public string AssetName { get; private set; } = string.Empty;

    public string? ExpectedLocation { get; private set; }
    public string? ActualLocation { get; private set; }

    public PhysicalVerificationResult Result { get; private set; }

    public string? ConditionNotes { get; private set; }
    public string? VerificationNotes { get; private set; }

    public Guid? VerifiedByUserId { get; private set; }
    public DateTime? VerifiedAtUtc { get; private set; }

    private FixedAssetPhysicalVerificationItem()
    {
    }

    public FixedAssetPhysicalVerificationItem(
        Guid tenantId,
        Guid verificationId,
        Guid? fixedAssetId,
        string assetCode,
        string assetName,
        string? expectedLocation = null)
        : base(tenantId)
    {
        if (verificationId == Guid.Empty)
            throw new ArgumentException("Verification ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(assetCode) ||
            assetCode.Trim().Length > 50)
            throw new ArgumentException(
                "A valid asset code is required (maximum 50 characters).");

        if (string.IsNullOrWhiteSpace(assetName) ||
            assetName.Trim().Length > 150)
            throw new ArgumentException(
                "A valid asset name is required (maximum 150 characters).");

        if (expectedLocation?.Length > 250)
            throw new ArgumentException(
                "Expected location cannot exceed 250 characters.");

        VerificationId = verificationId;
        FixedAssetId = fixedAssetId;
        AssetCode = assetCode.Trim();
        AssetName = assetName.Trim();
        ExpectedLocation = Normalize(expectedLocation);

        Result = fixedAssetId.HasValue
            ? PhysicalVerificationResult.PendingInspection
            : PhysicalVerificationResult.NotInRegister;
    }

    public void RecordVerification(
        PhysicalVerificationResult result,
        Guid verifiedByUserId,
        string? actualLocation = null,
        string? conditionNotes = null,
        string? verificationNotes = null)
    {
        if (VerifiedAtUtc.HasValue)
            throw new InvalidOperationException(
                "This asset has already been verified.");

        if (!Enum.IsDefined(result))
            throw new ArgumentException("Invalid verification result.");

        if (verifiedByUserId == Guid.Empty)
            throw new ArgumentException("Verifier user ID is required.");

        if (result == PhysicalVerificationResult.NotInRegister &&
            FixedAssetId.HasValue)
            throw new ArgumentException(
                "A registered asset cannot be marked as not in the register.");

        if (result != PhysicalVerificationResult.NotInRegister &&
            !FixedAssetId.HasValue)
            throw new ArgumentException(
                "An unregistered asset must be marked as not in the register.");

        ValidateLength(actualLocation, 250, "Actual location");
        ValidateLength(conditionNotes, 1000, "Condition notes");
        ValidateLength(verificationNotes, 1000, "Verification notes");

        Result = result;
        ActualLocation = Normalize(actualLocation);
        ConditionNotes = Normalize(conditionNotes);
        VerificationNotes = Normalize(verificationNotes);
        VerifiedByUserId = verifiedByUserId;
        VerifiedAtUtc = DateTime.UtcNow;
    }

    public void UpdateExpectedLocation(string? expectedLocation)
    {
        if (VerifiedAtUtc.HasValue)
            throw new InvalidOperationException(
                "Verified items cannot be modified.");

        ValidateLength(expectedLocation, 250, "Expected location");
        ExpectedLocation = Normalize(expectedLocation);
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static void ValidateLength(
        string? value,
        int maximumLength,
        string fieldName)
    {
        if (value?.Length > maximumLength)
            throw new ArgumentException(
                $"{fieldName} cannot exceed {maximumLength} characters.");
    }
}
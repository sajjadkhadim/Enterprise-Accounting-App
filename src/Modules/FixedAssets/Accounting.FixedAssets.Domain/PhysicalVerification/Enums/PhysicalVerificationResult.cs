namespace Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

public enum PhysicalVerificationResult
{
    Verified = 1,
    Missing = 2,
    Damaged = 3,
    NotInRegister = 4,
    LocationMismatch = 5,
    PendingInspection = 6
}
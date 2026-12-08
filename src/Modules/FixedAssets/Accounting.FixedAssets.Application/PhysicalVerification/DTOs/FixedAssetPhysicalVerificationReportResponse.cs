using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Application.PhysicalVerification.DTOs;

public sealed record FixedAssetPhysicalVerificationReportResponse(
    Guid VerificationId,
    string ReferenceNumber,
    string CampaignName,
    DateOnly VerificationDate,
    DateOnly? CompletionDate,
    PhysicalVerificationStatus Status,
    int TotalRegisteredAssets,
    int TotalItems,
    int VerifiedAssets,
    int MissingAssets,
    int DamagedAssets,
    int LocationMismatchAssets,
    int PendingInspectionAssets,
    int UnregisteredAssets,
    int OutstandingDiscrepancies,
    decimal CompletionPercentage,
    IReadOnlyList<FixedAssetPhysicalVerificationReportItemResponse> Items);
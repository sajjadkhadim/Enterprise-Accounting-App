namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipProjectDocumentResponse(
    Guid DocumentId,
    Guid CipProjectId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string? Description,
    Guid UploadedByUserId,
    DateTime UploadedAtUtc);
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed class FixedAssetCipProjectDocumentVersionResponse
{
    public Guid VersionId { get; init; }
    public Guid DocumentId { get; init; }
    public int VersionNumber { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public Guid UploadedByUserId { get; init; }
    public DateTime UploadedAtUtc { get; init; }
}
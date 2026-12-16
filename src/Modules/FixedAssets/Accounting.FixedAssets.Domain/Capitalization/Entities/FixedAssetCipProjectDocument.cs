using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipProjectDocument : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid CipProjectId { get; private set; }

    public string FileName { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;

    public long FileSizeBytes { get; private set; }

    public string? Description { get; private set; }

    public Guid UploadedByUserId { get; private set; }
    public DateTime UploadedAtUtc { get; private set; }

    public bool IsDeleted { get; private set; }

    private FixedAssetCipProjectDocument()
    {
    }

    public FixedAssetCipProjectDocument(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        string fileName,
        string storageKey,
        string contentType,
        long fileSizeBytes,
        Guid uploadedByUserId,
        string? description = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        if (uploadedByUserId == Guid.Empty)
            throw new ArgumentException("Uploader user ID is required.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        if (string.IsNullOrWhiteSpace(storageKey))
            throw new ArgumentException("Storage key is required.");

        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException("Content type is required.");

        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be positive.");

        CompanyId = companyId;
        CipProjectId = cipProjectId;
        FileName = fileName;
        StorageKey = storageKey;
        ContentType = contentType;
        FileSizeBytes = fileSizeBytes;
        UploadedByUserId = uploadedByUserId;
        UploadedAtUtc = DateTime.UtcNow;
        Description = description;
    }

    public void UpdateDescription(string? description)
    {
        if (IsDeleted)
            throw new InvalidOperationException(
                "Deleted documents cannot be modified.");

        Description = description;
    }

    public void MarkDeleted()
    {
        if (IsDeleted)
            throw new InvalidOperationException(
                "Document is already deleted.");

        IsDeleted = true;
    }

    public void UpdateFile(
    string fileName,
    string storageKey,
    string contentType,
    long fileSizeBytes,
    Guid uploadedByUserId,
    DateTime uploadedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.", nameof(fileName));

        if (string.IsNullOrWhiteSpace(storageKey))
            throw new ArgumentException("Storage key is required.", nameof(storageKey));

        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException("Content type is required.", nameof(contentType));

        if (fileSizeBytes <= 0)
            throw new ArgumentOutOfRangeException(nameof(fileSizeBytes));

        if (uploadedByUserId == Guid.Empty)
            throw new ArgumentException("Uploader ID is required.", nameof(uploadedByUserId));

        FileName = fileName;
        StorageKey = storageKey;
        ContentType = contentType;
        FileSizeBytes = fileSizeBytes;
        UploadedByUserId = uploadedByUserId;
        UploadedAtUtc = uploadedAtUtc;
    }
}
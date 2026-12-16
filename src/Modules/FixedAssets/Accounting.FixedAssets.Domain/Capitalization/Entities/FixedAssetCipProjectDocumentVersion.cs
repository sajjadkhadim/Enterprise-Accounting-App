using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipProjectDocumentVersion : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid DocumentId { get; private set; }

    public int VersionNumber { get; private set; }

    public string FileName { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;

    public long FileSizeBytes { get; private set; }

    public Guid UploadedByUserId { get; private set; }
    public DateTime UploadedAtUtc { get; private set; }

    private FixedAssetCipProjectDocumentVersion()
    {
    }

    public FixedAssetCipProjectDocumentVersion(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        int versionNumber,
        string fileName,
        string storageKey,
        string contentType,
        long fileSizeBytes,
        Guid uploadedByUserId,
        DateTime uploadedAtUtc)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (documentId == Guid.Empty)
            throw new ArgumentException("Document ID is required.");

        if (versionNumber <= 0)
            throw new ArgumentException("Version number must be positive.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        if (string.IsNullOrWhiteSpace(storageKey))
            throw new ArgumentException("Storage key is required.");

        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException("Content type is required.");

        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be positive.");

        if (uploadedByUserId == Guid.Empty)
            throw new ArgumentException("Uploader ID is required.");

        CompanyId = companyId;
        DocumentId = documentId;
        VersionNumber = versionNumber;
        FileName = fileName;
        StorageKey = storageKey;
        ContentType = contentType;
        FileSizeBytes = fileSizeBytes;
        UploadedByUserId = uploadedByUserId;
        UploadedAtUtc = uploadedAtUtc;
    }
}
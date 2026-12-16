using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Microsoft.Extensions.Options;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipProjectDocumentService
    : IFixedAssetCipProjectDocumentService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipProjectDocumentRepository _documentRepository;
    private readonly IFixedAssetCipProjectDocumentVersionRepository _versionRepository;
    private readonly IDocumentStorageService _storageService;
    private readonly DocumentStorageOptions _options;

    private static readonly Dictionary<string, string> AllowedFileTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = "application/pdf",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };

    public FixedAssetCipProjectDocumentService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipProjectDocumentRepository documentRepository,
        IFixedAssetCipProjectDocumentVersionRepository versionRepository,
        IDocumentStorageService storageService,
        IOptions<DocumentStorageOptions> options)
    {
        _projectRepository = projectRepository;
        _documentRepository = documentRepository;
        _versionRepository = versionRepository;
        _storageService = storageService;
        _options = options.Value;
    }

    public async Task<FixedAssetCipProjectDocumentResponse> UploadAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        Guid uploadedByUserId,
        Stream fileStream,
        string fileName,
        string contentType,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            projectId == Guid.Empty ||
            uploadedByUserId == Guid.Empty)
        {
            throw new ArgumentException("Tenant, company, project and uploader IDs are required.");
        }

        if (fileStream == null || !fileStream.CanRead || !fileStream.CanSeek)
            throw new ArgumentException("A readable, seekable file stream is required.");

        var project = await _projectRepository.GetByIdAsync(
            tenantId, companyId, projectId, cancellationToken);

        if (project == null)
            throw new InvalidOperationException("CIP project was not found.");

        var safeFileName = Path.GetFileName(fileName.Replace('\\', '/'));

        if (string.IsNullOrWhiteSpace(safeFileName))
            throw new ArgumentException("A valid file name is required.");

        var extension = Path.GetExtension(safeFileName);

        if (!AllowedFileTypes.TryGetValue(extension, out var expectedContentType) ||
            !string.Equals(contentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("File type is not allowed.");
        }

        var fileSize = fileStream.Length;

        if (fileSize <= 0)
            throw new ArgumentException("The uploaded file is empty.");

        var maxSizeBytes = (long)_options.MaxFileSizeMb * 1024 * 1024;

        if (fileSize > maxSizeBytes)
            throw new ArgumentException(
                $"File size exceeds the {_options.MaxFileSizeMb} MB limit.");

        var storageKey = await _storageService.SaveAsync(
            fileStream, safeFileName, cancellationToken);

        try
        {
            var document = new FixedAssetCipProjectDocument(
                tenantId,
                companyId,
                projectId,
                safeFileName,
                storageKey,
                expectedContentType,
                fileSize,
                uploadedByUserId,
                description);

            await _documentRepository.AddAsync(document, cancellationToken);
            await _documentRepository.SaveChangesAsync(cancellationToken);

            return Map(document);
        }
        catch
        {
            await _storageService.DeleteAsync(storageKey, CancellationToken.None);
            throw;
        }
    }

    public async Task<IReadOnlyList<FixedAssetCipProjectDocumentResponse>>
        GetByProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(
            tenantId, companyId, projectId, cancellationToken);

        if (project == null)
            throw new InvalidOperationException("CIP project was not found.");

        var documents = await _documentRepository.GetByProjectAsync(
            tenantId, companyId, projectId, cancellationToken);

        return documents.Select(Map).ToList();
    }

    public async Task<(Stream Content, string FileName, string ContentType)>
        DownloadAsync(
            Guid tenantId,
            Guid companyId,
            Guid documentId,
            CancellationToken cancellationToken = default)
    {
        var document = await _documentRepository.GetByIdAsync(
            tenantId, companyId, documentId, cancellationToken);

        if (document == null)
            throw new InvalidOperationException("Document was not found.");

        var content = await _storageService.GetAsync(
            document.StorageKey, cancellationToken);

        return (content, document.FileName, document.ContentType);
    }

    public async Task DeleteAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var document = await _documentRepository.GetByIdAsync(
            tenantId, companyId, documentId, cancellationToken);

        if (document == null)
            throw new InvalidOperationException("Document was not found.");

        document.MarkDeleted();

        await _documentRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<FixedAssetCipProjectDocumentVersionResponse> UploadNewVersionAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        Guid uploadedByUserId,
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken ct = default)
    {
        if (uploadedByUserId == Guid.Empty)
            throw new ArgumentException("Uploader ID is required.", nameof(uploadedByUserId));

        if (fileStream is null || !fileStream.CanRead || !fileStream.CanSeek)
            throw new ArgumentException("A readable, seekable file stream is required.", nameof(fileStream));

        if (fileStream.Length <= 0)
            throw new ArgumentException("The file cannot be empty.", nameof(fileStream));

        var maxSizeBytes = (long)_options.MaxFileSizeMb * 1024 * 1024;

        if (fileStream.Length > maxSizeBytes)
            throw new ArgumentException($"File exceeds the {_options.MaxFileSizeMb} MB limit.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var allowedTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = "application/pdf",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };

        if (!allowedTypes.TryGetValue(extension, out var expectedContentType) ||
            !string.Equals(contentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Unsupported file extension or content type.");
        }

        var document = await _documentRepository.GetByIdAsync(
            tenantId, companyId, documentId, ct);

        if (document is null || document.IsDeleted)
            throw new InvalidOperationException("Document was not found.");

        var existingVersions = await _versionRepository.GetByDocumentAsync(
            tenantId, companyId, documentId, ct);

        var latestVersionNumber = await _versionRepository.GetLatestVersionNumberAsync(
            tenantId, companyId, documentId, ct);

        // Seed the original file as version 1 when upgrading documents
        // that existed before versioning was introduced.
        if (latestVersionNumber == 0)
        {
            var originalVersion = new FixedAssetCipProjectDocumentVersion(
                tenantId,
                companyId,
                documentId,
                1,
                document.FileName,
                document.StorageKey,
                document.ContentType,
                document.FileSizeBytes,
                document.UploadedByUserId,
                document.UploadedAtUtc);

            await _versionRepository.AddAsync(originalVersion, ct);
            await _versionRepository.SaveChangesAsync(ct);

            latestVersionNumber = 1;
        }

        var nextVersionNumber = latestVersionNumber + 1;

        fileStream.Position = 0;

        var newStorageKey = await _storageService.SaveAsync(
            fileStream, fileName, ct);

        try
        {
            var uploadedAtUtc = DateTime.UtcNow;

            var newVersion = new FixedAssetCipProjectDocumentVersion(
                tenantId,
                companyId,
                documentId,
                nextVersionNumber,
                Path.GetFileName(fileName),
                newStorageKey,
                contentType,
                fileStream.Length,
                uploadedByUserId,
                uploadedAtUtc);

            await _versionRepository.AddAsync(newVersion, ct);

            document.UpdateFile(
                Path.GetFileName(fileName),
                newStorageKey,
                contentType,
                fileStream.Length,
                uploadedByUserId,
                uploadedAtUtc);

            await _documentRepository.SaveChangesAsync(ct);
            await _versionRepository.SaveChangesAsync(ct);

            return new FixedAssetCipProjectDocumentVersionResponse
            {
                VersionId = newVersion.Id,
                DocumentId = documentId,
                VersionNumber = nextVersionNumber,
                FileName = newVersion.FileName,
                ContentType = newVersion.ContentType,
                FileSizeBytes = newVersion.FileSizeBytes,
                UploadedByUserId = newVersion.UploadedByUserId,
                UploadedAtUtc = newVersion.UploadedAtUtc
            };
        }
        catch
        {
            await _storageService.DeleteAsync(newStorageKey, ct);
            throw;
        }
    }

    public async Task<IReadOnlyList<FixedAssetCipProjectDocumentVersionResponse>> GetVersionHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken ct = default)
    {
        var document = await _documentRepository.GetByIdAsync(
            tenantId, companyId, documentId, ct);

        if (document is null || document.IsDeleted)
            throw new InvalidOperationException("Document was not found.");

        var versions = await _versionRepository.GetByDocumentAsync(
            tenantId, companyId, documentId, ct);

        return versions
            .OrderByDescending(v => v.VersionNumber)
            .Select(v => new FixedAssetCipProjectDocumentVersionResponse
            {
                VersionId = v.Id,
                DocumentId = v.DocumentId,
                VersionNumber = v.VersionNumber,
                FileName = v.FileName,
                ContentType = v.ContentType,
                FileSizeBytes = v.FileSizeBytes,
                UploadedByUserId = v.UploadedByUserId,
                UploadedAtUtc = v.UploadedAtUtc
            })
            .ToList();
    }

    public async Task<(Stream Content, string FileName, string ContentType)> DownloadVersionAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        int versionNumber,
        CancellationToken ct = default)
    {
        if (versionNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(versionNumber));

        var document = await _documentRepository.GetByIdAsync(
            tenantId, companyId, documentId, ct);

        if (document is null || document.IsDeleted)
            throw new InvalidOperationException("Document was not found.");

        var versions = await _versionRepository.GetByDocumentAsync(
            tenantId, companyId, documentId, ct);

        var version = versions.FirstOrDefault(v => v.VersionNumber == versionNumber);

        if (version is null)
            throw new InvalidOperationException("Document version was not found.");

        var content = await _storageService.GetAsync(version.StorageKey, ct);

        return (content, version.FileName, version.ContentType);
    }

    private static FixedAssetCipProjectDocumentResponse Map(
        FixedAssetCipProjectDocument document)
    {
        return new FixedAssetCipProjectDocumentResponse(
            document.Id,
            document.CipProjectId,
            document.FileName,
            document.ContentType,
            document.FileSizeBytes,
            document.Description,
            document.UploadedByUserId,
            document.UploadedAtUtc);
    }
}
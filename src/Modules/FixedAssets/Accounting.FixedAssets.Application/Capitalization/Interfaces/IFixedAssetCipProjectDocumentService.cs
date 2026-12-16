using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipProjectDocumentService
{
    Task<FixedAssetCipProjectDocumentResponse> UploadAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        Guid uploadedByUserId,
        Stream fileStream,
        string fileName,
        string contentType,
        string? description = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipProjectDocumentResponse>> GetByProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<(Stream Content, string FileName, string ContentType)> DownloadAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipProjectDocumentVersionResponse> UploadNewVersionAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        Guid uploadedByUserId,
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken ct = default);

    Task<IReadOnlyList<FixedAssetCipProjectDocumentVersionResponse>> GetVersionHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        CancellationToken ct = default);

    Task<(Stream Content, string FileName, string ContentType)> DownloadVersionAsync(
        Guid tenantId,
        Guid companyId,
        Guid documentId,
        int versionNumber,
        CancellationToken ct = default);

}
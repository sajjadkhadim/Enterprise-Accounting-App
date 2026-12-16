namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IDocumentStorageService
{
    Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default);

    Task<Stream> GetAsync(
        string storageKey,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default);
}
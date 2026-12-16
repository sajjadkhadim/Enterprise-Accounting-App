using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Microsoft.Extensions.Options;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Services;

public sealed class LocalDocumentStorageService : IDocumentStorageService
{
    private readonly DocumentStorageOptions _options;

    public LocalDocumentStorageService(
        IOptions<DocumentStorageOptions> options)
    {
        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.RootPath))
            throw new InvalidOperationException(
                "Document storage root path is not configured.");

        Directory.CreateDirectory(_options.RootPath);
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        if (fileStream == null || !fileStream.CanRead)
            throw new ArgumentException("A readable file stream is required.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        var extension = Path.GetExtension(fileName);

        var storageKey = $"{Guid.NewGuid():N}{extension}";
        var filePath = GetSafePath(storageKey);

        await using var output = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true);

        await fileStream.CopyToAsync(output, cancellationToken);

        return storageKey;
    }

    public Task<Stream> GetAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = GetSafePath(storageKey);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Document was not found.");

        Stream stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        return Task.FromResult(stream);
    }

    public Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = GetSafePath(storageKey);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }

    private string GetSafePath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey) ||
            storageKey != Path.GetFileName(storageKey) ||
            storageKey.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Invalid document storage key.");
        }

        return Path.Combine(_options.RootPath, storageKey);
    }
}
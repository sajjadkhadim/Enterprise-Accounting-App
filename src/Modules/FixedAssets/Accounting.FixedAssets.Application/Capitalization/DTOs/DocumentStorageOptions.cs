namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed class DocumentStorageOptions
{
    public const string SectionName = "DocumentStorage";

    public string Provider { get; set; } = "Local";

    public string RootPath { get; set; } = string.Empty;

    public int MaxFileSizeMb { get; set; } = 25;
}
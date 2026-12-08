
namespace Accounting.FixedAssets.Application.Depreciation.DTOs;

public sealed record ExportFixedAssetDepreciationVarianceResponse(
    byte[] Content,
    string FileName,
    string ContentType);

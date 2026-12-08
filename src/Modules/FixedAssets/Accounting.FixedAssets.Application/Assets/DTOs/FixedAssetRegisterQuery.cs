
namespace Accounting.FixedAssets.Application.Assets.DTOs;

public sealed record FixedAssetRegisterQuery(
    int Page = 1,
    int PageSize = 20,
    string? SearchTerm = null,
    Guid? CategoryId = null,
    int? Status = null,
    DateOnly? AcquisitionDateFrom = null,
    DateOnly? AcquisitionDateTo = null,
    int? DepreciationMethod = null,
    int? AcquisitionType = null,
    string? SerialNumber = null,
    string SortBy = "AssetCode",
    string SortDirection = "ASC");

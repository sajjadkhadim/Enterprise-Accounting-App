
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class GetFixedAssetRegisterService
{
    private static readonly string[] AllowedSortFields =
    [
        "AssetCode",
        "Name",
        "AcquisitionDate",
        "AcquisitionCost",
        "AccumulatedDepreciation",
        "NetBookValue"
    ];

    private readonly IFixedAssetRegisterRepository _repository;

    public GetFixedAssetRegisterService(
        IFixedAssetRegisterRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetRegisterResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetRegisterQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (query.Page < 1)
            throw new ArgumentException(
                "Page must be greater than zero.");

        if (query.PageSize < 1 || query.PageSize > 200)
            throw new ArgumentException(
                "Page size must be between 1 and 200.");

        if ((long)(query.Page - 1) * query.PageSize > int.MaxValue)
            throw new ArgumentException(
                "The requested page is too large.");

        if (query.AcquisitionDateFrom.HasValue &&
            query.AcquisitionDateTo.HasValue &&
            query.AcquisitionDateFrom > query.AcquisitionDateTo)
        {
            throw new ArgumentException(
                "Acquisition date from cannot be later than acquisition date to.");
        }

        if (query.Status.HasValue &&
            !Enum.IsDefined(typeof(FixedAssetStatus), query.Status.Value))
        {
            throw new ArgumentException(
                "The specified asset status is invalid.");
        }

        if (query.DepreciationMethod.HasValue &&
            !Enum.IsDefined(
                typeof(DepreciationMethod),
                query.DepreciationMethod.Value))
        {
            throw new ArgumentException(
                "The specified depreciation method is invalid.");
        }

        if (query.AcquisitionType.HasValue &&
            !Enum.IsDefined(
                typeof(AssetAcquisitionType),
                query.AcquisitionType.Value))
        {
            throw new ArgumentException(
                "The specified acquisition type is invalid.");
        }

        if (!AllowedSortFields.Contains(
                query.SortBy?.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid sort field. Allowed fields: " +
                string.Join(", ", AllowedSortFields));
        }

        if (!string.Equals(
                query.SortDirection,
                "ASC",
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(
                query.SortDirection,
                "DESC",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Sort direction must be ASC or DESC.");
        }

        return await _repository.GetRegisterAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}


using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class GetFixedAssetRegisterService
{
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
            throw new ArgumentException("Page must be greater than zero.");

        if (query.PageSize < 1 || query.PageSize > 200)
            throw new ArgumentException(
                "Page size must be between 1 and 200.");

        if (query.AcquisitionDateFrom.HasValue &&
            query.AcquisitionDateTo.HasValue &&
            query.AcquisitionDateFrom > query.AcquisitionDateTo)
        {
            throw new ArgumentException(
                "Acquisition date from cannot be later than acquisition date to.");
        }

        return await _repository.GetRegisterAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}

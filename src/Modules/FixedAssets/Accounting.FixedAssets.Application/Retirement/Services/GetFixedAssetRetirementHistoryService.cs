
using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class GetFixedAssetRetirementHistoryService
{
    private readonly IFixedAssetRetirementHistoryRepository _repository;

    public GetFixedAssetRetirementHistoryService(
        IFixedAssetRetirementHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<FixedAssetRetirementHistoryResponse>>
        ExecuteAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid retirementId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            retirementId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        var history = await _repository.GetByRetirementIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            retirementId,
            cancellationToken);

        return history.Select(x => new FixedAssetRetirementHistoryResponse(
            x.Id,
            x.RetirementId,
            x.Status,
            x.Action,
            x.PerformedByUserId,
            x.Notes,
            x.PerformedAtUtc)).ToList();
    }
}

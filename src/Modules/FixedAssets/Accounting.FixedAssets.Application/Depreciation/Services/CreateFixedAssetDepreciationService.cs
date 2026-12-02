using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class CreateFixedAssetDepreciationService
{
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetDepreciationRepository _depreciationRepository;

    public CreateFixedAssetDepreciationService(
        IFixedAssetRepository assetRepository,
        IFixedAssetDepreciationRepository depreciationRepository)
    {
        _assetRepository = assetRepository;
        _depreciationRepository = depreciationRepository;
    }

    public async Task<FixedAssetDepreciationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CreateFixedAssetDepreciationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.PeriodStartDate == default ||
            request.PeriodEndDate < request.PeriodStartDate)
            throw new ArgumentException("Invalid depreciation period.");

        var asset = await _assetRepository.GetForUpdateAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.FixedAssetId,
            cancellationToken);

        if (asset is null)
            throw new InvalidOperationException("Fixed asset was not found.");

        var existing = await _depreciationRepository.GetByAssetAndPeriodAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.FixedAssetId,
            request.PeriodStartDate,
            request.PeriodEndDate,
            cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "A depreciation record already exists for this asset and period.");

        var accumulatedBefore = asset.AccumulatedDepreciation;

        asset.RecordDepreciation(request.DepreciationAmount);

        var depreciation = new FixedAssetDepreciation(
            tenantId,
            companyId,
            accountingBookId,
            asset.Id,
            request.PeriodStartDate,
            request.PeriodEndDate,
            request.DepreciationAmount,
            accumulatedBefore);

        await _depreciationRepository.AddAsync(
            depreciation, cancellationToken);

        // Both repositories use the same scoped AppDbContext.
        await _depreciationRepository.SaveChangesAsync(cancellationToken);

        return new FixedAssetDepreciationResponse(
            depreciation.Id,
            depreciation.FixedAssetId,
            depreciation.PeriodStartDate,
            depreciation.PeriodEndDate,
            depreciation.DepreciationAmount,
            depreciation.AccumulatedDepreciationBefore,
            depreciation.AccumulatedDepreciationAfter,
            depreciation.JournalEntryId,
            depreciation.Status,
            depreciation.CreatedAtUtc,
            depreciation.PostedAtUtc,
            depreciation.ReversedAtUtc);
    }
}
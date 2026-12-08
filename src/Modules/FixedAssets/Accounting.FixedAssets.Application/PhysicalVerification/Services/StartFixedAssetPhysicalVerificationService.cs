using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class StartFixedAssetPhysicalVerificationService
{
    private readonly IFixedAssetPhysicalVerificationRepository _verificationRepository;
    private readonly IFixedAssetPhysicalVerificationItemRepository _itemRepository;
    private readonly IFixedAssetPhysicalVerificationAuditLogRepository _auditRepository;
    private readonly IFixedAssetRepository _assetRepository;

    public StartFixedAssetPhysicalVerificationService(
        IFixedAssetPhysicalVerificationRepository verificationRepository,
        IFixedAssetPhysicalVerificationItemRepository itemRepository,
        IFixedAssetPhysicalVerificationAuditLogRepository auditRepository,
        IFixedAssetRepository assetRepository)
    {
        _verificationRepository = verificationRepository;
        _itemRepository = itemRepository;
        _auditRepository = auditRepository;
        _assetRepository = assetRepository;
    }

    public async Task<int> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid verificationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            verificationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        var verification = await _verificationRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            verificationId,
            cancellationToken);

        if (verification is null)
            throw new KeyNotFoundException("Physical verification campaign not found.");

        if (verification.Status != PhysicalVerificationStatus.Draft)
            throw new InvalidOperationException("Only draft campaigns can be started.");

        var existingItems = await _itemRepository.GetByVerificationAsync(
            tenantId, verificationId, cancellationToken);

        if (existingItems.Count > 0)
            throw new InvalidOperationException(
                "This campaign has already been populated with verification items.");

        var assets = await _assetRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            verification.VerificationDate,
            cancellationToken);

        var items = assets.Select(asset =>
            new FixedAssetPhysicalVerificationItem(
                tenantId,
                verificationId,
                asset.Id,
                asset.AssetCode,
                asset.Name));

        await _itemRepository.AddRangeAsync(items, cancellationToken);

        verification.Start();

        await _auditRepository.AddAsync(
            new FixedAssetPhysicalVerificationAuditLog(
                tenantId,
                companyId,
                accountingBookId,
                verificationId,
                null,
                PhysicalVerificationAuditAction.Started,
                PhysicalVerificationStatus.Draft.ToString(),
                PhysicalVerificationStatus.InProgress.ToString(),
                $"Campaign started with {assets.Count} registered assets.",
                userId),
            cancellationToken);

        await _itemRepository.SaveChangesAsync(cancellationToken);

        return assets.Count;
    }
}
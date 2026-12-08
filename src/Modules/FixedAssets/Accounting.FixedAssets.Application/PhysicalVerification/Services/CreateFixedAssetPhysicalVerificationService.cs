using Accounting.FixedAssets.Application.PhysicalVerification.DTOs;
using Accounting.FixedAssets.Domain.PhysicalVerification.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;

namespace Accounting.FixedAssets.Application.PhysicalVerification.Services;

public sealed class CreateFixedAssetPhysicalVerificationService
{
    private readonly IFixedAssetPhysicalVerificationRepository _repository;
    private readonly IFixedAssetPhysicalVerificationAuditLogRepository _auditRepository;

    public CreateFixedAssetPhysicalVerificationService(
        IFixedAssetPhysicalVerificationRepository repository,
        IFixedAssetPhysicalVerificationAuditLogRepository auditRepository)
    {
        _repository = repository;
        _auditRepository = auditRepository;
    }

    public async Task<FixedAssetPhysicalVerificationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetPhysicalVerificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and user IDs are required.");
        }

        ArgumentNullException.ThrowIfNull(request);

        var referenceNumber = request.ReferenceNumber?.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.");

        var exists = await _repository.ExistsByReferenceNumberAsync(
            tenantId,
            companyId,
            accountingBookId,
            referenceNumber,
            cancellationToken);

        if (exists)
            throw new InvalidOperationException(
                "A physical verification campaign with this reference number already exists.");

        var verification = new FixedAssetPhysicalVerification(
            tenantId,
            companyId,
            accountingBookId,
            referenceNumber,
            request.Name,
            request.Description,
            request.VerificationDate,
            userId);

        await _repository.AddAsync(verification, cancellationToken);

        await _auditRepository.AddAsync(
            new FixedAssetPhysicalVerificationAuditLog(
                tenantId,
                companyId,
                accountingBookId,
                verification.Id,
                null,
                PhysicalVerificationAuditAction.Created,
                null,
                verification.Status.ToString(),
                "Physical verification campaign created.",
                userId),
            cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        return new FixedAssetPhysicalVerificationResponse(
            verification.Id,
            verification.CompanyId,
            verification.AccountingBookId,
            verification.ReferenceNumber,
            verification.Name,
            verification.Description,
            verification.VerificationDate,
            verification.CompletionDate,
            verification.Status,
            verification.CreatedByUserId,
            verification.CompletedByUserId,
            verification.CreatedAtUtc,
            verification.CompletedAtUtc);
    }
}
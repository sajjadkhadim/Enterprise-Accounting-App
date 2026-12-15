using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class RecloseFixedAssetCipPeriodService
    : IFixedAssetCipPeriodRecloseService
{
    private readonly IFixedAssetCipPeriodCloseRepository _closeRepository;
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipPeriodCloseValidationService _validationService;
    private readonly IFixedAssetCipPeriodCloseAuditRepository _auditRepository;

    public RecloseFixedAssetCipPeriodService(
        IFixedAssetCipPeriodCloseRepository closeRepository,
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipPeriodCloseValidationService validationService,
        IFixedAssetCipPeriodCloseAuditRepository auditRepository)
    {
        _closeRepository = closeRepository;
        _projectRepository = projectRepository;
        _validationService = validationService;
        _auditRepository = auditRepository;
    }

    public async Task<FixedAssetCipPeriodCloseResponse> ReclosePeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        RecloseFixedAssetCipPeriodRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty ||
            request.AccountingBookId == Guid.Empty ||
            request.FiscalPeriodId == Guid.Empty)
        {
            throw new ArgumentException("Required identifiers cannot be empty.");
        }

        var close = await _closeRepository.GetByPeriodAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.FiscalPeriodId,
            cancellationToken);

        if (close is null)
            throw new InvalidOperationException(
                "CIP period close record was not found.");

        if (close.Status != "Reopened")
            throw new InvalidOperationException(
                "Only reopened CIP periods can be closed again.");

        var validation = await _validationService.ValidatePeriodCloseAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.FiscalPeriodId,
            cancellationToken);

        if (!validation.IsReadyToClose)
        {
            var issues = string.Join("; ", validation.ValidationIssues);

            throw new InvalidOperationException(
                $"CIP period is not ready to close: {issues}");
        }

        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var currencies = projects
            .Select(x => x.CurrencyCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (currencies.Count > 1)
            throw new InvalidOperationException(
                "CIP projects contain multiple currencies and cannot be reclosed together.");

        var currencyCode = currencies.Count == 0
            ? "AED"
            : currencies[0];

        var totalAccumulatedCost = projects.Sum(
            x => x.TotalAccumulatedCost);

        close.Reclose(
            userId,
            validation.TotalProjects,
            validation.ReconciledProjects,
            totalAccumulatedCost,
            currencyCode,
            request.ClosingComments);

        await _auditRepository.AddAsync(
            new FixedAssetCipPeriodCloseAudit(
                tenantId,
                companyId,
                close.Id,
                "Reclosed",
                userId,
                request.ClosingComments),
            cancellationToken);

        await _closeRepository.SaveChangesAsync(cancellationToken);

        return new FixedAssetCipPeriodCloseResponse(
            close.Id,
            close.AccountingBookId,
            close.FiscalPeriodId,
            close.ClosedAtUtc,
            close.ClosedByUserId,
            close.TotalProjects,
            close.ReconciledProjects,
            close.TotalAccumulatedCost,
            close.CurrencyCode,
            close.Status,
            close.ClosingComments);
    }
}
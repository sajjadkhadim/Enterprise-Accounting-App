
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class CloseFixedAssetCipPeriodService
    : IFixedAssetCipPeriodCloseService
{
    private readonly IFixedAssetCipPeriodCloseRepository _closeRepository;
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipPeriodCloseValidationService _validationService;
    private readonly IFixedAssetCipPeriodCloseAuditRepository _auditRepository;

    public CloseFixedAssetCipPeriodService(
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

    public async Task<FixedAssetCipPeriodCloseResponse> ClosePeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CloseFixedAssetCipPeriodRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and user IDs are required.");
        }

        if (request.AccountingBookId == Guid.Empty ||
            request.FiscalPeriodId == Guid.Empty)
        {
            throw new ArgumentException(
                "Accounting book and fiscal period IDs are required.");
        }

        var existingClose = await _closeRepository.GetByPeriodAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.FiscalPeriodId,
            cancellationToken);

        if (existingClose is not null)
        {
            throw new InvalidOperationException(
                "This CIP period has already been closed.");
        }

        var validation = await _validationService.ValidatePeriodCloseAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.FiscalPeriodId,
            cancellationToken);

        if (!validation.IsReadyToClose)
        {
            throw new InvalidOperationException(
                "CIP period cannot be closed: " +
                string.Join(" | ", validation.ValidationIssues));
        }

        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var currencyCodes = projects
            .Select(x => x.CurrencyCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (currencyCodes.Length > 1)
        {
            throw new InvalidOperationException(
                "CIP period closing requires all company CIP projects to use one currency.");
        }

        // AED is the entity's existing default when there are no projects.
        var currencyCode = currencyCodes.Length == 1
            ? currencyCodes[0]
            : "AED";

        var totalAccumulatedCost = projects.Sum(
            x => x.TotalAccumulatedCost);

        var periodClose = new FixedAssetCipPeriodClose(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.FiscalPeriodId,
            userId,
            validation.TotalProjects,
            validation.ReconciledProjects,
            totalAccumulatedCost,
            currencyCode,
            request.ClosingComments);

        await _closeRepository.AddAsync(
            periodClose,
            cancellationToken);

        var audit = new FixedAssetCipPeriodCloseAudit(
            tenantId,
            companyId,
            periodClose.Id,
            "Closed",
            userId,
            request.ClosingComments);

        await _auditRepository.AddAsync(
            audit,
            cancellationToken);

        await _closeRepository.SaveChangesAsync(
            cancellationToken);

        return Map(periodClose);
    }

    public async Task<FixedAssetCipPeriodCloseResponse?> GetCloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default)
    {
        var periodClose = await _closeRepository.GetByPeriodAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        return periodClose is null ? null : Map(periodClose);
    }

    private static FixedAssetCipPeriodCloseResponse Map(
        FixedAssetCipPeriodClose close)
    {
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

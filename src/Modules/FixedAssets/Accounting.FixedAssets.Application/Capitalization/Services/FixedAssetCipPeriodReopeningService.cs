using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipPeriodReopeningService
    : IFixedAssetCipPeriodReopeningService
{
    private readonly IFixedAssetCipPeriodCloseRepository _closeRepository;
    private readonly IFixedAssetCipPeriodReopeningRequestRepository _requestRepository;
    private readonly IFixedAssetCipPeriodCloseAuditRepository _auditRepository;

    public FixedAssetCipPeriodReopeningService(
        IFixedAssetCipPeriodCloseRepository closeRepository,
        IFixedAssetCipPeriodReopeningRequestRepository requestRepository,
        IFixedAssetCipPeriodCloseAuditRepository auditRepository)
    {
        _closeRepository = closeRepository;
        _requestRepository = requestRepository;
        _auditRepository = auditRepository;
    }

    public async Task<FixedAssetCipPeriodReopeningRequestResponse>
        RequestReopeningAsync(
            Guid tenantId,
            Guid companyId,
            Guid userId,
            RequestFixedAssetCipPeriodReopeningRequest request,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException("A reopening reason is required.");

        var close = await _closeRepository.GetByPeriodAsync(
            tenantId, companyId,
            request.AccountingBookId,
            request.FiscalPeriodId,
            cancellationToken);

        if (close is null || close.Status != "Closed")
            throw new InvalidOperationException(
                "Only an existing closed CIP period can be reopened.");

        var existingRequests =
            await _requestRepository.GetByPeriodCloseAsync(
                tenantId, companyId, close.Id, cancellationToken);

        if (existingRequests.Any(x => x.Status == "Pending"))
            throw new InvalidOperationException(
                "A pending reopening request already exists for this period.");

        var reopeningRequest = new FixedAssetCipPeriodReopeningRequest(
            tenantId,
            companyId,
            close.Id,
            userId,
            request.Reason);

        await _requestRepository.AddAsync(
            reopeningRequest, cancellationToken);

        await _auditRepository.AddAsync(
            new FixedAssetCipPeriodCloseAudit(
                tenantId,
                companyId,
                close.Id,
                "ReopeningRequested",
                userId,
                request.Reason),
            cancellationToken);

        await _requestRepository.SaveChangesAsync(cancellationToken);

        return MapResponse(reopeningRequest, close);
    }

    public async Task<FixedAssetCipPeriodReopeningRequestResponse>
        ApproveRequestAsync(
            Guid tenantId,
            Guid companyId,
            Guid userId,
            Guid requestId,
            ReviewFixedAssetCipPeriodReopeningRequest request,
            CancellationToken cancellationToken = default)
    {
        var reopeningRequest = await GetRequestOrThrowAsync(
            tenantId, companyId, requestId, cancellationToken);

        var close = await GetCloseOrThrowAsync(
            tenantId, companyId,
            reopeningRequest.PeriodCloseId,
            cancellationToken);

        if (close.Status != "Closed")
            throw new InvalidOperationException(
                "The CIP period is no longer closed.");

        reopeningRequest.Approve(userId, request.Comments);

        await _auditRepository.AddAsync(
            new FixedAssetCipPeriodCloseAudit(
                tenantId,
                companyId,
                close.Id,
                "ReopeningApproved",
                userId,
                request.Comments),
            cancellationToken);

        await _requestRepository.SaveChangesAsync(cancellationToken);

        return MapResponse(reopeningRequest, close);
    }

    public async Task<FixedAssetCipPeriodReopeningRequestResponse>
        RejectRequestAsync(
            Guid tenantId,
            Guid companyId,
            Guid userId,
            Guid requestId,
            ReviewFixedAssetCipPeriodReopeningRequest request,
            CancellationToken cancellationToken = default)
    {
        var reopeningRequest = await GetRequestOrThrowAsync(
            tenantId, companyId, requestId, cancellationToken);

        var close = await GetCloseOrThrowAsync(
            tenantId, companyId,
            reopeningRequest.PeriodCloseId,
            cancellationToken);

        reopeningRequest.Reject(
            userId,
            request.Comments ?? string.Empty);

        await _auditRepository.AddAsync(
            new FixedAssetCipPeriodCloseAudit(
                tenantId,
                companyId,
                close.Id,
                "ReopeningRejected",
                userId,
                request.Comments),
            cancellationToken);

        await _requestRepository.SaveChangesAsync(cancellationToken);

        return MapResponse(reopeningRequest, close);
    }

    public async Task<FixedAssetCipPeriodCloseResponse>
        ExecuteReopeningAsync(
            Guid tenantId,
            Guid companyId,
            Guid userId,
            Guid requestId,
            CancellationToken cancellationToken = default)
    {
        var reopeningRequest = await GetRequestOrThrowAsync(
            tenantId, companyId, requestId, cancellationToken);

        if (reopeningRequest.Status != "Approved")
            throw new InvalidOperationException(
                "Only an approved reopening request can be executed.");

        var close = await GetCloseOrThrowAsync(
            tenantId, companyId,
            reopeningRequest.PeriodCloseId,
            cancellationToken);

        close.Reopen();

        await _auditRepository.AddAsync(
            new FixedAssetCipPeriodCloseAudit(
                tenantId,
                companyId,
                close.Id,
                "Reopened",
                userId,
                reopeningRequest.Reason),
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

    public async Task<IReadOnlyList<FixedAssetCipPeriodReopeningRequestResponse>>
        GetRequestsAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid fiscalPeriodId,
            CancellationToken cancellationToken = default)
    {
        var close = await _closeRepository.GetByPeriodAsync(
            tenantId, companyId,
            accountingBookId, fiscalPeriodId,
            cancellationToken);

        if (close is null)
            return Array.Empty<FixedAssetCipPeriodReopeningRequestResponse>();

        var requests = await _requestRepository.GetByPeriodCloseAsync(
            tenantId, companyId, close.Id, cancellationToken);

        return requests
            .Select(x => MapResponse(x, close))
            .ToList();
    }

    private async Task<FixedAssetCipPeriodReopeningRequest>
        GetRequestOrThrowAsync(
            Guid tenantId,
            Guid companyId,
            Guid requestId,
            CancellationToken cancellationToken)
    {
        return await _requestRepository.GetByIdAsync(
                   tenantId, companyId, requestId, cancellationToken)
               ?? throw new InvalidOperationException(
                   "CIP period reopening request was not found.");
    }

    private async Task<FixedAssetCipPeriodClose> GetCloseOrThrowAsync(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        CancellationToken cancellationToken)
    {
        return await _closeRepository.GetByIdAsync(
                   tenantId, companyId, periodCloseId, cancellationToken)
               ?? throw new InvalidOperationException(
                   "CIP period close record was not found.");
    }

    private static FixedAssetCipPeriodReopeningRequestResponse MapResponse(
        FixedAssetCipPeriodReopeningRequest request,
        FixedAssetCipPeriodClose close)
    {
        return new FixedAssetCipPeriodReopeningRequestResponse(
            request.Id,
            request.PeriodCloseId,
            close.AccountingBookId,
            close.FiscalPeriodId,
            request.RequestedByUserId,
            request.RequestedAtUtc,
            request.Reason,
            request.Status,
            request.ReviewedByUserId,
            request.ReviewedAtUtc,
            request.ReviewComments);
    }
}
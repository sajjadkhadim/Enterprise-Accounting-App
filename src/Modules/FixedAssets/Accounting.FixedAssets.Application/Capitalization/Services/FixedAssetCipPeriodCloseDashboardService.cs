using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipPeriodCloseDashboardService
    : IFixedAssetCipPeriodCloseDashboardService
{
    private readonly IFixedAssetCipPeriodCloseRepository _closeRepository;
    private readonly IFixedAssetCipPeriodCloseAuditRepository _auditRepository;
    private readonly IFixedAssetCipPeriodReopeningRequestRepository _requestRepository;

    public FixedAssetCipPeriodCloseDashboardService(
        IFixedAssetCipPeriodCloseRepository closeRepository,
        IFixedAssetCipPeriodCloseAuditRepository auditRepository,
        IFixedAssetCipPeriodReopeningRequestRepository requestRepository)
    {
        _closeRepository = closeRepository;
        _auditRepository = auditRepository;
        _requestRepository = requestRepository;
    }

    public async Task<FixedAssetCipPeriodCloseDashboardResponse> GetDashboardAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var closes = await _closeRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var pendingRequests = 0;
        var approvedRequests = 0;
        var rejectedRequests = 0;
        var reclosedPeriods = 0;

        foreach (var close in closes)
        {
            var requests = await _requestRepository.GetByPeriodCloseAsync(
                tenantId,
                companyId,
                close.Id,
                cancellationToken);

            pendingRequests += requests.Count(x => x.Status == "Pending");
            approvedRequests += requests.Count(x => x.Status == "Approved");
            rejectedRequests += requests.Count(x => x.Status == "Rejected");

            var auditHistory = await _auditRepository.GetByPeriodCloseAsync(
                tenantId,
                companyId,
                close.Id,
                cancellationToken);

            if (auditHistory.Any(x => x.Action == "Reclosed"))
                reclosedPeriods++;
        }

        var latestClose = closes
            .OrderByDescending(x => x.ClosedAtUtc)
            .FirstOrDefault();

        var recentClosures = closes
            .OrderByDescending(x => x.ClosedAtUtc)
            .Take(10)
            .Select(x => new FixedAssetCipPeriodCloseResponse(
                x.Id,
                x.AccountingBookId,
                x.FiscalPeriodId,
                x.ClosedAtUtc,
                x.ClosedByUserId,
                x.TotalProjects,
                x.ReconciledProjects,
                x.TotalAccumulatedCost,
                x.CurrencyCode,
                x.Status,
                x.ClosingComments))
            .ToList();

        return new FixedAssetCipPeriodCloseDashboardResponse(
            TotalPeriods: closes.Count,
            ClosedPeriods: closes.Count(x => x.Status == "Closed"),
            ReopenedPeriods: closes.Count(x => x.Status == "Reopened"),
            ReclosedPeriods: reclosedPeriods,
            PendingReopeningRequests: pendingRequests,
            ApprovedReopeningRequests: approvedRequests,
            RejectedReopeningRequests: rejectedRequests,
            TotalAccumulatedCost: latestClose?.TotalAccumulatedCost ?? 0m,
            CurrencyCode: latestClose?.CurrencyCode ?? "AED",
            GeneratedAtUtc: DateTime.UtcNow,
            RecentClosures: recentClosures);
    }
}
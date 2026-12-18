
using Accounting.Application.Abstractions;
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Application.Requisitions.DTOs;
using Accounting.Purchasing.Application.Requisitions.Interfaces;
using Accounting.Purchasing.Domain.Approvals.Constants;
using Accounting.Purchasing.Domain.Requisitions.Entities;
using Accounting.Purchasing.Domain.Requisitions.Enums;
using Accounting.Purchasing.Domain.Requisitions.Interfaces;

namespace Accounting.Purchasing.Application.Requisitions.Services;

public sealed class PurchaseRequisitionService : IPurchaseRequisitionService
{
    private readonly IPurchaseRequisitionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IApprovalPolicyService _approvalPolicyService;
    private readonly IApprovalWorkflowService _approvalWorkflowService;

    public PurchaseRequisitionService(
        IPurchaseRequisitionRepository repository,
        IUnitOfWork unitOfWork,
        IApprovalPolicyService approvalPolicyService,
        IApprovalWorkflowService approvalWorkflowService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _approvalPolicyService = approvalPolicyService;
        _approvalWorkflowService = approvalWorkflowService;
    }

    public async Task<PurchaseRequisitionResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CreatePurchaseRequisitionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty || companyId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and user IDs are required.");

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A requisition must contain at least one line.");


        var requisitionNumber = request.RequisitionNumber?.Trim();

        if (string.IsNullOrWhiteSpace(requisitionNumber))
            throw new ArgumentException("Requisition number is required.");

        if (await _repository.ExistsByNumberAsync(
           requisitionNumber,
            tenantId,
            companyId,
            cancellationToken))
        {
            throw new InvalidOperationException(
                "A requisition with this number already exists.");
        }

        var requisition = new PurchaseRequisition(
            tenantId,
            companyId,
            requisitionNumber,
            request.RequisitionDateUtc,
            userId,
            request.Description);

        var lineNumber = 1;

        foreach (var line in request.Lines)
        {
            ArgumentNullException.ThrowIfNull(line);

            requisition.AddLine(new PurchaseRequisitionLine(
                companyId,
                lineNumber++,
                line.ItemDescription,
                line.RequestedQuantity,
                line.UnitOfMeasure,
                line.EstimatedUnitPrice,
                line.CurrencyCode,
                line.RequiredDateUtc,
                line.ItemCode,
                line.Notes));
        }

        await _repository.AddAsync(requisition, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(requisition);
    }

    public async Task<PurchaseRequisitionResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default)
    {
        var requisition = await _repository.GetByIdAsync(
            tenantId, companyId, requisitionId, cancellationToken);

        return requisition is null ? null : Map(requisition);
    }

    public async Task<(IReadOnlyList<PurchaseRequisitionResponse> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? search,
        PurchaseRequisitionStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _repository.SearchAsync(
            tenantId, companyId, search, status, page, pageSize, cancellationToken);

        return (
            result.Items.Select(Map).ToList(),
            result.TotalCount);
    }


    public async Task<PurchaseRequisitionResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var requisition = await GetRequiredAsync(
                    tenantId, companyId, requisitionId, ct);

                var pricedLines = requisition.Lines.ToList();

                if (pricedLines.Any(x =>
                    !x.EstimatedUnitPrice.HasValue ||
                    string.IsNullOrWhiteSpace(x.CurrencyCode)))
                {
                    throw new InvalidOperationException(
                        "Every requisition line must have an estimated unit price and currency before submission.");
                }

                var currencies = pricedLines
                    .Select(x => x.CurrencyCode!.Trim().ToUpperInvariant())
                    .Distinct()
                    .ToList();

                if (currencies.Count != 1)
                {
                    throw new InvalidOperationException(
                        "All requisition lines must use the same currency.");
                }

                var currencyCode = currencies[0];

                var documentAmount = pricedLines.Sum(x =>
                    x.RequestedQuantity * x.EstimatedUnitPrice!.Value);

                var policy = await _approvalPolicyService
                    .GetActiveByDocumentTypeAsync(
                        tenantId,
                        companyId,
                        ApprovalDocumentTypes.PurchaseRequisition,
                        ct);

                if (policy is null)
                {
                    throw new InvalidOperationException(
                        "No active purchase requisition approval policy is configured for this company.");
                }

                requisition.Submit();

                var workflow = await _approvalWorkflowService.CreateAsync(
                    tenantId,
                    companyId,
                    new CreateApprovalWorkflowRequest(
                        ApprovalDocumentTypes.PurchaseRequisition,
                        requisition.Id,
                        requisition.RequisitionNumber,
                        documentAmount,
                        currencyCode,
                        policy.Steps
                            .OrderBy(x => x.StepNumber)
                            .Select(x => new CreateApprovalStepRequest(
                                x.StepNumber,
                                x.AssignedApproverUserId))
                            .ToList()),
                    ct);

                requisition.LinkApprovalWorkflow(workflow.Id);

                await _repository.SaveChangesAsync(ct);

                return Map(requisition);
            },
            cancellationToken);
    }


    public Task<PurchaseRequisitionResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        Guid approverUserId,
        CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException(
            "Purchase requisitions must be approved through their approval workflow.");
    }

    public async Task<PurchaseRequisitionResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException(
            "Purchase requisitions must be rejected through their approval workflow.");
    }


    public async Task CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var requisition = await GetRequiredAsync(
                    tenantId, companyId, requisitionId, ct);

                requisition.Cancel();

                if (requisition.ApprovalWorkflowId.HasValue)
                {
                    await _approvalWorkflowService.CancelAsync(
                        tenantId,
                        companyId,
                        requisition.ApprovalWorkflowId.Value,
                        ct);
                }

                await _repository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }

    private async Task<PurchaseRequisition> GetRequiredAsync(
        Guid tenantId,
        Guid companyId,
        Guid requisitionId,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
            tenantId, companyId, requisitionId, cancellationToken)
            ?? throw new InvalidOperationException(
                "Purchase requisition was not found.");
    }

    private static PurchaseRequisitionResponse Map(
        PurchaseRequisition requisition)
    {
        return new PurchaseRequisitionResponse(
            requisition.Id,
            requisition.CompanyId,
            requisition.RequisitionNumber,
            requisition.RequisitionDateUtc,
            requisition.RequestedByUserId,
            requisition.Description,
            requisition.Status,
            requisition.SubmittedAtUtc,
            requisition.ApprovedAtUtc,
            requisition.ApprovedByUserId,
            requisition.ApprovalWorkflowId,
            requisition.CreatedAtUtc,
            requisition.Lines.Select(line =>
                new PurchaseRequisitionLineResponse(
                    line.Id,
                    line.LineNumber,
                    line.ItemDescription,
                    line.ItemCode,
                    line.RequestedQuantity,
                    line.UnitOfMeasure,
                    line.EstimatedUnitPrice,
                    line.CurrencyCode,
                    line.RequiredDateUtc,
                    line.Notes)).ToList());
    }
}

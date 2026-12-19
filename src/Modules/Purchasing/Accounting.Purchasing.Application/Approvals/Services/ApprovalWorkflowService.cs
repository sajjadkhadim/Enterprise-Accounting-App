
using Accounting.Application.Abstractions;
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Domain.Approvals.Constants;
using Accounting.Purchasing.Domain.Approvals.Entities;
using Accounting.Purchasing.Domain.Approvals.Enums;
using Accounting.Purchasing.Domain.Approvals.Interfaces;
using Accounting.Purchasing.Domain.Invoices.Interfaces;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;
using Accounting.Purchasing.Domain.Requisitions.Interfaces;

namespace Accounting.Purchasing.Application.Approvals.Services;

public sealed class ApprovalWorkflowService : IApprovalWorkflowService
{
    private readonly IApprovalWorkflowRepository _repository;
    private readonly IPurchaseRequisitionRepository _requisitionRepository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly ISupplierInvoiceRepository _supplierInvoiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ApprovalWorkflowService(
        IApprovalWorkflowRepository repository,
        IPurchaseRequisitionRepository requisitionRepository,
        IPurchaseOrderRepository purchaseOrderRepository,
        ISupplierInvoiceRepository supplierInvoiceRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _requisitionRepository = requisitionRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _supplierInvoiceRepository = supplierInvoiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApprovalWorkflowResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateApprovalWorkflowRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company IDs are required.");

        if (request.Steps is null || request.Steps.Count == 0)
            throw new ArgumentException("At least one approval step is required.");

        var orderedSteps = request.Steps
            .OrderBy(x => x.StepNumber)
            .ToList();

        if (orderedSteps.Any(x => x.StepNumber <= 0 ||
                                   x.AssignedApproverUserId == Guid.Empty))
            throw new ArgumentException("Approval steps contain invalid values.");

        if (orderedSteps.Select(x => x.StepNumber).Distinct().Count()
            != orderedSteps.Count)
            throw new ArgumentException("Approval step numbers must be unique.");

        for (var i = 0; i < orderedSteps.Count; i++)
        {
            if (orderedSteps[i].StepNumber != i + 1)
                throw new ArgumentException(
                    "Approval step numbers must start at 1 and be consecutive.");
        }

        var existing = await _repository.GetByDocumentAsync(
            tenantId,
            companyId,
            request.DocumentType,
            request.DocumentId,
            cancellationToken);

        if (existing is not null)
            throw new InvalidOperationException(
                "An approval workflow already exists for this document.");

        var workflow = new ApprovalWorkflow(
            tenantId,
            companyId,
            request.DocumentType,
            request.DocumentId,
            request.DocumentNumber,
            request.DocumentAmount,
            request.CurrencyCode);

        foreach (var stepRequest in orderedSteps)
        {
            workflow.AddStep(new ApprovalStep(
                stepRequest.StepNumber,
                stepRequest.AssignedApproverUserId));
        }

        workflow.Start();

        await _repository.AddAsync(workflow, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(workflow);
    }

    public async Task<ApprovalWorkflowResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken = default)
    {
        var workflow = await _repository.GetByIdAsync(
            tenantId, companyId, workflowId, cancellationToken);

        return workflow is null ? null : Map(workflow);
    }

    public async Task<ApprovalWorkflowResponse?> GetByDocumentAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var workflow = await _repository.GetByDocumentAsync(
            tenantId, companyId, documentType, documentId, cancellationToken);

        return workflow is null ? null : Map(workflow);
    }

    public async Task<ApprovalWorkflowResponse> ApproveStepAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        Guid approverUserId,
        string? comments = null,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var workflow = await GetWorkflowAsync(
                    tenantId, companyId, workflowId, ct);

                var currentStep = GetCurrentPendingStep(workflow);

                if (currentStep.AssignedApproverUserId != approverUserId)
                    throw new InvalidOperationException(
                        "Only the currently assigned approver can approve this step.");

                currentStep.Approve(approverUserId, comments);

                var isCompleted = workflow.Steps.All(x =>
                    x.Status == ApprovalStatus.Approved ||
                    x.Status == ApprovalStatus.Skipped);

                if (isCompleted)
                {
                    workflow.Complete();

                    if (workflow.DocumentType == ApprovalDocumentTypes.PurchaseRequisition)
                    {
                        var requisition = await _requisitionRepository.GetByIdAsync(
                            tenantId,
                            companyId,
                            workflow.DocumentId,
                            ct);

                        if (requisition is null)
                            throw new InvalidOperationException(
                                "The purchase requisition linked to this workflow was not found.");

                        if (requisition.ApprovalWorkflowId != workflow.Id)
                            throw new InvalidOperationException(
                                "The purchase requisition is not linked to this approval workflow.");

                        requisition.Approve(approverUserId);
                    }

                    if (workflow.DocumentType == ApprovalDocumentTypes.PurchaseOrder)
                    {
                        var purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
                            tenantId,
                            companyId,
                            workflow.DocumentId,
                            ct);

                        if (purchaseOrder is null)
                            throw new InvalidOperationException(
                                "The purchase order linked to this workflow was not found.");

                        if (purchaseOrder.ApprovalWorkflowId != workflow.Id)
                            throw new InvalidOperationException(
                                "The purchase order is not linked to this approval workflow.");

                        purchaseOrder.Approve(approverUserId);
                    }

                    if (workflow.DocumentType == ApprovalDocumentTypes.SupplierInvoice)
                    {
                        var invoice = await _supplierInvoiceRepository.GetByIdAsync(
                            tenantId,
                            companyId,
                            workflow.DocumentId,
                            ct);

                        if (invoice is null)
                            throw new InvalidOperationException(
                                "The supplier invoice linked to this workflow was not found.");

                        if (invoice.ApprovalWorkflowId != workflow.Id)
                            throw new InvalidOperationException(
                                "The supplier invoice is not linked to this approval workflow.");

                        invoice.Approve(approverUserId);
                    }
                }

                await _repository.SaveChangesAsync(ct);

                return Map(workflow);
            },
            cancellationToken);
    }

    public async Task<ApprovalWorkflowResponse> RejectStepAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        Guid approverUserId,
        string? comments = null,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var workflow = await GetWorkflowAsync(
                    tenantId, companyId, workflowId, ct);

                var currentStep = GetCurrentPendingStep(workflow);

                if (currentStep.AssignedApproverUserId != approverUserId)
                    throw new InvalidOperationException(
                        "Only the currently assigned approver can reject this step.");

                currentStep.Reject(approverUserId, comments);
                workflow.Reject();

                if (workflow.DocumentType == ApprovalDocumentTypes.PurchaseRequisition)
                {
                    var requisition = await _requisitionRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        workflow.DocumentId,
                        ct);

                    if (requisition is null)
                        throw new InvalidOperationException(
                            "The purchase requisition linked to this workflow was not found.");

                    if (requisition.ApprovalWorkflowId != workflow.Id)
                        throw new InvalidOperationException(
                            "The purchase requisition is not linked to this approval workflow.");

                    requisition.Reject();
                }

                if (workflow.DocumentType == ApprovalDocumentTypes.PurchaseOrder)
                {
                    var purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        workflow.DocumentId,
                        ct);

                    if (purchaseOrder is null)
                        throw new InvalidOperationException(
                            "The purchase order linked to this workflow was not found.");

                    if (purchaseOrder.ApprovalWorkflowId != workflow.Id)
                        throw new InvalidOperationException(
                            "The purchase order is not linked to this approval workflow.");

                    purchaseOrder.Reject();
                }

                if (workflow.DocumentType == ApprovalDocumentTypes.SupplierInvoice)
                {
                    var invoice = await _supplierInvoiceRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        workflow.DocumentId,
                        ct);

                    if (invoice is null)
                        throw new InvalidOperationException(
                            "The supplier invoice linked to this workflow was not found.");

                    if (invoice.ApprovalWorkflowId != workflow.Id)
                        throw new InvalidOperationException(
                            "The supplier invoice is not linked to this approval workflow.");

                    invoice.Reject();
                }

                await _repository.SaveChangesAsync(ct);

                return Map(workflow);
            },
            cancellationToken);
    }

    public async Task CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var workflow = await GetWorkflowAsync(
                    tenantId, companyId, workflowId, ct);

                workflow.Cancel();

                if (workflow.DocumentType == ApprovalDocumentTypes.PurchaseRequisition)
                {
                    var requisition = await _requisitionRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        workflow.DocumentId,
                        ct);

                    if (requisition is null)
                        throw new InvalidOperationException(
                            "The purchase requisition linked to this workflow was not found.");

                    if (requisition.ApprovalWorkflowId != workflow.Id)
                        throw new InvalidOperationException(
                            "The purchase requisition is not linked to this approval workflow.");

                    requisition.Cancel();

                    await _requisitionRepository.SaveChangesAsync(ct);
                }

                if (workflow.DocumentType == ApprovalDocumentTypes.PurchaseOrder)
                {
                    var purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        workflow.DocumentId,
                        ct);

                    if (purchaseOrder is null)
                        throw new InvalidOperationException(
                            "The purchase order linked to this workflow was not found.");

                    if (purchaseOrder.ApprovalWorkflowId != workflow.Id)
                        throw new InvalidOperationException(
                            "The purchase order is not linked to this approval workflow.");

                    purchaseOrder.Cancel();
                }

                if (workflow.DocumentType == ApprovalDocumentTypes.SupplierInvoice)
                {
                    var invoice = await _supplierInvoiceRepository.GetByIdAsync(
                        tenantId,
                        companyId,
                        workflow.DocumentId,
                        ct);

                    if (invoice is null)
                        throw new InvalidOperationException(
                            "The supplier invoice linked to this workflow was not found.");

                    if (invoice.ApprovalWorkflowId != workflow.Id)
                        throw new InvalidOperationException(
                            "The supplier invoice is not linked to this approval workflow.");

                    invoice.Cancel();
                }

                await _repository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }


    private async Task<ApprovalWorkflow> GetWorkflowAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
                   tenantId, companyId, workflowId, cancellationToken)
               ?? throw new KeyNotFoundException("Approval workflow not found.");
    }

    private static ApprovalStep GetCurrentPendingStep(
        ApprovalWorkflow workflow)
    {
        if (workflow.Status != ApprovalWorkflowStatus.InProgress)
            throw new InvalidOperationException(
                "The approval workflow is not in progress.");

        return workflow.Steps
            .OrderBy(x => x.StepNumber)
            .FirstOrDefault(x => x.Status == ApprovalStatus.Pending)
            ?? throw new InvalidOperationException(
                "No pending approval step was found.");
    }

    private static ApprovalWorkflowResponse Map(ApprovalWorkflow workflow)
    {
        return new ApprovalWorkflowResponse(
            workflow.Id,
            workflow.CompanyId,
            workflow.DocumentType,
            workflow.DocumentId,
            workflow.DocumentNumber,
            workflow.DocumentAmount,
            workflow.CurrencyCode,
            workflow.Status,
            workflow.CreatedAtUtc,
            workflow.CompletedAtUtc,
            workflow.Steps
                .OrderBy(x => x.StepNumber)
                .Select(x => new ApprovalStepResponse(
                    x.Id,
                    x.StepNumber,
                    x.AssignedApproverUserId,
                    x.Status,
                    x.ActionedByUserId,
                    x.ActionedAtUtc,
                    x.Comments))
                .ToList());
    }
}

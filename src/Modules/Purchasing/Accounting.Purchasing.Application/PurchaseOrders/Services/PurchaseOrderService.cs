using Accounting.AccountsPayable.Domain.Suppliers.Repositories;
using Accounting.Application.Abstractions;
using Accounting.Inventory.Domain.Item.Interfaces;
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Application.PurchaseOrders.DTOs;
using Accounting.Purchasing.Application.PurchaseOrders.Interfaces;
using Accounting.Purchasing.Domain.Approvals.Constants;
using Accounting.Purchasing.Domain.PurchaseOrders.Entities;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;
using Accounting.Purchasing.Domain.Quotations.Interfaces;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;

namespace Accounting.Purchasing.Application.PurchaseOrders.Services;

public sealed class PurchaseOrderService : IPurchaseOrderService
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly ISupplierQuotationRepository _quotationRepository;
    private readonly IRequestForQuotationRepository _rfqRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IApprovalPolicyService _approvalPolicyService;
    private readonly IApprovalWorkflowService _approvalWorkflowService;
    private readonly IInventoryItemRepository _inventoryItemRepository;

    public PurchaseOrderService(
        IPurchaseOrderRepository repository,
        ISupplierRepository supplierRepository,
        ISupplierQuotationRepository quotationRepository,
        IRequestForQuotationRepository rfqRepository,
        IUnitOfWork unitOfWork,
        IApprovalPolicyService approvalPolicyService,
        IApprovalWorkflowService approvalWorkflowService,
        IInventoryItemRepository inventoryItemRepository)
    {
        _repository = repository;
        _supplierRepository = supplierRepository;
        _quotationRepository = quotationRepository;
        _rfqRepository = rfqRepository;
        _unitOfWork = unitOfWork;
        _approvalPolicyService = approvalPolicyService;
        _approvalWorkflowService = approvalWorkflowService;
        _inventoryItemRepository = inventoryItemRepository;
    }


    public async Task<PurchaseOrderResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreatePurchaseOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A purchase order must contain at least one line.");

        var supplier = await _supplierRepository.GetByIdAsync(
            request.SupplierId,
            tenantId,
            companyId,
            cancellationToken);

        if (supplier is null)
            throw new InvalidOperationException("Supplier was not found.");

        foreach (var lineRequest in request.Lines)
        {
            if (lineRequest.InventoryItemId is not Guid inventoryItemId)
                continue;

            var inventoryItem = await _inventoryItemRepository.GetByIdAsync(
                tenantId,
                companyId,
                inventoryItemId,
                cancellationToken);

            if (inventoryItem is null)
            {
                throw new InvalidOperationException(
                    $"Inventory item '{inventoryItemId}' was not found for this tenant and company.");
            }
        }

        if (request.RequestForQuotationId.HasValue)
        {
            var rfq = await _rfqRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.RequestForQuotationId.Value,
                cancellationToken);

            if (rfq is null)
                throw new InvalidOperationException(
                    "The referenced RFQ was not found.");
        }

        if (request.SupplierQuotationId.HasValue)
        {
            var quotation = await _quotationRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.SupplierQuotationId.Value,
                cancellationToken);

            if (quotation is null)
                throw new InvalidOperationException(
                    "The referenced supplier quotation was not found.");

            if (quotation.SupplierId != request.SupplierId)
                throw new InvalidOperationException(
                    "The quotation belongs to a different supplier.");

            if (quotation.RequestForQuotationId !=
                request.RequestForQuotationId)
                throw new InvalidOperationException(
                    "The quotation does not belong to the specified RFQ.");

            if (quotation.Status is not (
                Accounting.Purchasing.Domain.Quotations.Enums.SupplierQuotationStatus.Submitted
                or Accounting.Purchasing.Domain.Quotations.Enums.SupplierQuotationStatus.Accepted))
                throw new InvalidOperationException(
                    "Only submitted or accepted quotations can be referenced.");

            if (!string.Equals(
                quotation.CurrencyCode,
                request.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Purchase order currency must match the quotation currency.");
        }

        if (await _repository.ExistsByNumberAsync(
                tenantId,
                companyId,
                request.PurchaseOrderNumber,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "A purchase order with this number already exists.");
        }

        var purchaseOrder = new PurchaseOrder(
            tenantId,
            companyId,
            request.SupplierId,
            request.PurchaseOrderNumber,
            request.PurchaseOrderDateUtc,
            request.CurrencyCode,
            createdByUserId,
            request.RequestForQuotationId,
            request.SupplierQuotationId,
            request.ExpectedDeliveryDateUtc,
            request.PaymentTerms,
            request.DeliveryTerms,
            request.ShippingAddress,
            request.Notes);

        foreach (var lineRequest in request.Lines)
        {
            purchaseOrder.AddLine(new PurchaseOrderLine(
                lineRequest.LineNumber,
                lineRequest.ItemDescription,
                lineRequest.OrderedQuantity,
                lineRequest.UnitOfMeasure,
                lineRequest.UnitPrice,
                lineRequest.DiscountPercentage,
                lineRequest.TaxPercentage,
                lineRequest.ItemCode,
                lineRequest.ExpectedDeliveryDateUtc,
                lineRequest.Notes,
                lineRequest.InventoryItemId));
        }

        await _repository.AddAsync(purchaseOrder, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return PurchaseOrderResponse.FromEntity(purchaseOrder);
    }

    public async Task<PurchaseOrderResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        var purchaseOrder = await _repository.GetByIdAsync(
            tenantId, companyId, purchaseOrderId, cancellationToken);

        return purchaseOrder is null
            ? null
            : PurchaseOrderResponse.FromEntity(purchaseOrder);
    }

    public async Task<PurchaseOrderListResponse> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId,
        PurchaseOrderStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var (items, totalCount) = await _repository.SearchAsync(
            tenantId,
            companyId,
            supplierId,
            status,
            search,
            page,
            pageSize,
            cancellationToken);

        return new PurchaseOrderListResponse(
            items.Select(PurchaseOrderResponse.FromEntity).ToList(),
            totalCount,
            page,
            pageSize);
    }

    public async Task<PurchaseOrderResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var purchaseOrder = await GetRequiredAsync(
                    tenantId,
                    companyId,
                    purchaseOrderId,
                    ct);

                var policy = await _approvalPolicyService.GetActiveByDocumentTypeAsync(
                    tenantId,
                    companyId,
                    ApprovalDocumentTypes.PurchaseOrder,
                    ct);

                if (policy is null)
                {
                    throw new InvalidOperationException(
                        "No active approval policy is configured for purchase orders.");
                }

                var workflow = await _approvalWorkflowService.CreateAsync(
                    tenantId,
                    companyId,
                    new CreateApprovalWorkflowRequest(
                        ApprovalDocumentTypes.PurchaseOrder,
                        purchaseOrder.Id,
                        purchaseOrder.PurchaseOrderNumber,
                        purchaseOrder.GrandTotal,
                        purchaseOrder.CurrencyCode,
                        policy.Steps
                            .OrderBy(step => step.StepNumber)
                            .Select(step => new CreateApprovalStepRequest(
                                step.StepNumber,
                                step.AssignedApproverUserId))
                            .ToList()),
                    ct);

                purchaseOrder.LinkApprovalWorkflow(workflow.Id);
                purchaseOrder.Submit();

                await _repository.SaveChangesAsync(ct);

                return PurchaseOrderResponse.FromEntity(purchaseOrder);
            },
            cancellationToken);
    }

    public async Task<PurchaseOrderResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        Guid approvedByUserId,
        CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException(
            "Purchase orders must be approved through the approval workflow.");
    }

    public async Task<PurchaseOrderResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException(
            "Purchase orders must be rejected through the approval workflow.");
    }

    public async Task<PurchaseOrderResponse> MarkSentToSupplierAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        var purchaseOrder = await GetRequiredAsync(
            tenantId, companyId, purchaseOrderId, cancellationToken);

        purchaseOrder.MarkSentToSupplier();
        await _repository.SaveChangesAsync(cancellationToken);

        return PurchaseOrderResponse.FromEntity(purchaseOrder);
    }

    public async Task<PurchaseOrderResponse> CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var purchaseOrder = await GetRequiredAsync(
                    tenantId,
                    companyId,
                    purchaseOrderId,
                    ct);

                if (purchaseOrder.ApprovalWorkflowId.HasValue)
                {
                    await _approvalWorkflowService.CancelAsync(
                        tenantId,
                        companyId,
                        purchaseOrder.ApprovalWorkflowId.Value,
                        ct);
                }
                else
                {
                    purchaseOrder.Cancel();
                }

                await _repository.SaveChangesAsync(ct);

                return PurchaseOrderResponse.FromEntity(purchaseOrder);
            },
            cancellationToken);
    }

    private async Task<PurchaseOrder> GetRequiredAsync(
        Guid tenantId,
        Guid companyId,
        Guid purchaseOrderId,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
                   tenantId, companyId, purchaseOrderId, cancellationToken)
               ?? throw new InvalidOperationException(
                   "Purchase order was not found.");
    }
}
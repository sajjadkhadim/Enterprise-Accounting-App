
using Accounting.AccountsPayable.Domain.Suppliers.Enums;
using Accounting.AccountsPayable.Domain.Suppliers.Repositories;
using Accounting.Application.Abstractions;
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Application.Invoices.DTOs;
using Accounting.Purchasing.Application.Invoices.Interfaces;
using Accounting.Purchasing.Domain.Approvals.Constants;
using Accounting.Purchasing.Domain.Invoices.Entities;
using Accounting.Purchasing.Domain.Invoices.Enums;
using Accounting.Purchasing.Domain.Invoices.Interfaces;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;

namespace Accounting.Purchasing.Application.Invoices.Services;

public sealed class SupplierInvoiceService : ISupplierInvoiceService
{
    private readonly ISupplierInvoiceRepository _invoiceRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IApprovalPolicyService _approvalPolicyService;
    private readonly IApprovalWorkflowService _approvalWorkflowService;

    public SupplierInvoiceService(
        ISupplierInvoiceRepository invoiceRepository,
        ISupplierRepository supplierRepository,
        IPurchaseOrderRepository purchaseOrderRepository,
        IUnitOfWork unitOfWork,
        IApprovalPolicyService approvalPolicyService,
        IApprovalWorkflowService approvalWorkflowService)
    {
        _invoiceRepository = invoiceRepository;
        _supplierRepository = supplierRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _unitOfWork = unitOfWork;
        _approvalPolicyService = approvalPolicyService;
        _approvalWorkflowService = approvalWorkflowService;
    }

    public async Task<SupplierInvoiceResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateSupplierInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A supplier invoice must contain at least one line.");

        if (request.Lines.Any(x =>
                !x.InventoryItemId.HasValue &&
                !x.AccountId.HasValue))
        {
            throw new InvalidOperationException(
                "Every non-inventory invoice line must specify an expense or asset account.");
        }

        var supplier = await _supplierRepository.GetByIdAsync(
            request.SupplierId,
            tenantId,
            companyId,
            cancellationToken);

        if (supplier is null)
            throw new KeyNotFoundException("Supplier was not found.");

        if (supplier.Status != SupplierStatus.Active)
            throw new InvalidOperationException(
                "Only active suppliers can be invoiced.");

        if (!string.Equals(
                supplier.CurrencyCode,
                request.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Invoice currency must match the supplier currency.");
        }

        if (await _invoiceRepository.ExistsByNumberAsync(
                tenantId,
                companyId,
                request.SupplierId,
                request.InvoiceNumber,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "An invoice with this number already exists for this supplier.");
        }

        if (request.PurchaseOrderId.HasValue)
        {
            var purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.PurchaseOrderId.Value,
                cancellationToken);

            if (purchaseOrder is null)
                throw new KeyNotFoundException(
                    "Purchase order was not found.");

            if (purchaseOrder.SupplierId != request.SupplierId)
                throw new InvalidOperationException(
                    "Purchase order supplier does not match the invoice supplier.");

            if (!string.Equals(
                    purchaseOrder.CurrencyCode,
                    request.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Invoice currency must match the purchase order currency.");
            }

            if (purchaseOrder.Status is
                PurchaseOrderStatus.Draft or
                PurchaseOrderStatus.PendingApproval or
                PurchaseOrderStatus.Rejected or
                PurchaseOrderStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "The purchase order is not available for invoicing.");
            }

            var purchaseOrderLines = purchaseOrder.Lines.ToDictionary(
                x => x.Id);

            foreach (var lineRequest in request.Lines)
            {
                if (!lineRequest.PurchaseOrderLineId.HasValue)
                    throw new InvalidOperationException(
                        "Every invoice line linked to a purchase order must reference a purchase order line.");

                if (!purchaseOrderLines.TryGetValue(
                        lineRequest.PurchaseOrderLineId.Value,
                        out var purchaseOrderLine))
                {
                    throw new InvalidOperationException(
                        "An invoice line references a line that does not belong to the purchase order.");
                }

                if (purchaseOrderLine.InventoryItemId !=
                    lineRequest.InventoryItemId)
                {
                    throw new InvalidOperationException(
                        "Invoice inventory item does not match the purchase order line.");
                }
            }
        }
        else if (request.Lines.Any(x => x.PurchaseOrderLineId.HasValue))
        {
            throw new InvalidOperationException(
                "Purchase order line references require a linked purchase order.");
        }

        var invoice = new SupplierInvoice(
            tenantId,
            companyId,
            request.SupplierId,
            request.InvoiceNumber,
            request.InvoiceDateUtc,
            request.CurrencyCode,
            request.CreatedByUserId,
            request.PurchaseOrderId,
            request.DueDateUtc,
            request.SupplierReference,
            request.Notes);

        foreach (var lineRequest in request.Lines)
        {
            var line = new SupplierInvoiceLine(
                lineRequest.LineNumber,
                lineRequest.ItemDescription,
                lineRequest.InvoicedQuantity,
                lineRequest.UnitOfMeasure,
                lineRequest.UnitPrice,
                lineRequest.DiscountPercentage,
                lineRequest.TaxPercentage,
                lineRequest.PurchaseOrderLineId,
                lineRequest.InventoryItemId,
                lineRequest.AccountId,
                lineRequest.ItemCode);

            invoice.AddLine(line);
        }

        await _invoiceRepository.AddAsync(invoice, cancellationToken);
        await _invoiceRepository.SaveChangesAsync(cancellationToken);

        return Map(invoice);
    }

    public async Task<SupplierInvoiceResponse> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await GetInvoiceAsync(
            tenantId, companyId, invoiceId, cancellationToken);

        return Map(invoice);
    }

    public async Task<IReadOnlyList<SupplierInvoiceResponse>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? supplierId = null,
        string? invoiceNumber = null,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.SearchAsync(
            tenantId,
            companyId,
            supplierId,
            invoiceNumber,
            cancellationToken);

        return invoices.Select(Map).ToList();
    }

    public async Task<SupplierInvoiceResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var invoice = await _invoiceRepository.GetByIdAsync(
               tenantId,
               companyId,
               invoiceId,
               ct);

                if (invoice is null)
                    throw new KeyNotFoundException("Supplier invoice not found.");

                if (invoice.Status != SupplierInvoiceStatus.Matched)
                {
                    throw new InvalidOperationException(
                        "Only fully matched supplier invoices can be submitted for approval.");
                }

                if (invoice.ApprovalWorkflowId.HasValue)
                {
                    throw new InvalidOperationException(
                        "An approval workflow is already linked to this invoice.");
                }

                var policy = await _approvalPolicyService.GetActiveByDocumentTypeAsync(
                    tenantId,
                    companyId,
                    ApprovalDocumentTypes.SupplierInvoice,
                    ct);

                if (policy is null)
                {
                    throw new InvalidOperationException(
                        "No active approval policy is configured for supplier invoices.");
                }

                var workflow = await _approvalWorkflowService.CreateAsync(
                    tenantId,
                    companyId,
                    new CreateApprovalWorkflowRequest(
                        ApprovalDocumentTypes.SupplierInvoice,
                        invoice.Id,
                        invoice.InvoiceNumber,
                        invoice.GrandTotal,
                        invoice.CurrencyCode,
                        policy.Steps
                            .OrderBy(step => step.StepNumber)
                            .Select(step => new CreateApprovalStepRequest(
                                step.StepNumber,
                                step.AssignedApproverUserId))
                            .ToList()),
                    ct);

                invoice.LinkApprovalWorkflow(workflow.Id);

                await _invoiceRepository.SaveChangesAsync(ct);

                return Map(invoice);
            },
            cancellationToken);
    }

    private async Task<SupplierInvoice> GetInvoiceAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId,
            companyId,
            invoiceId,
            cancellationToken);

        return invoice ?? throw new KeyNotFoundException(
            "Supplier invoice was not found.");
    }

    private static SupplierInvoiceResponse Map(SupplierInvoice invoice)
    {
        return new SupplierInvoiceResponse(
            invoice.Id,
            invoice.CompanyId,
            invoice.AccountingBookId,
            invoice.SupplierBillId,
            invoice.JournalEntryId,
            invoice.SupplierId,
            invoice.PurchaseOrderId,
            invoice.InvoiceNumber,
            invoice.InvoiceDateUtc,
            invoice.DueDateUtc,
            invoice.CurrencyCode,
            invoice.SupplierReference,
            invoice.Notes,
            invoice.Status.ToString(),
            invoice.CreatedByUserId,
            invoice.CreatedAtUtc,
            invoice.SubmittedAtUtc,
            invoice.ApprovedAtUtc,
            invoice.ApprovedByUserId,
            invoice.PostedAtUtc,
            invoice.Subtotal,
            invoice.TotalDiscount,
            invoice.TotalTax,
            invoice.GrandTotal,
            invoice.Lines.Select(line => new SupplierInvoiceLineResponse(
                line.Id,
                line.LineNumber,
                line.PurchaseOrderLineId,
                line.InventoryItemId,
                line.AccountId,
                line.ItemDescription,
                line.ItemCode,
                line.InvoicedQuantity,
                line.UnitOfMeasure,
                line.UnitPrice,
                line.DiscountPercentage,
                line.TaxPercentage,
                line.Subtotal,
                line.DiscountAmount,
                line.TaxAmount,
                line.LineTotal)).ToList());
    }
}

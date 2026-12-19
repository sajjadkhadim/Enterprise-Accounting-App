using Accounting.Inventory.Domain.GoodsReceipts.Interfaces;
using Accounting.Purchasing.Application.Invoices.DTOs;
using Accounting.Purchasing.Application.Invoices.Interfaces;
using Accounting.Purchasing.Domain.Invoices.Entities;
using Accounting.Purchasing.Domain.Invoices.Enums;
using Accounting.Purchasing.Domain.Invoices.Interfaces;
using Accounting.Purchasing.Domain.PurchaseOrders.Interfaces;

namespace Accounting.Purchasing.Application.Invoices.Services;

public sealed class SupplierInvoiceMatchingService : ISupplierInvoiceMatchingService
{
    private readonly ISupplierInvoiceRepository _invoiceRepository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly IGoodsReceiptRepository _goodsReceiptRepository;
    private readonly ISupplierInvoiceMatchingAuditRepository _auditRepository;

    public SupplierInvoiceMatchingService(
        ISupplierInvoiceRepository invoiceRepository,
        IPurchaseOrderRepository purchaseOrderRepository,
        IGoodsReceiptRepository goodsReceiptRepository,
        ISupplierInvoiceMatchingAuditRepository auditRepository)
    {
        _invoiceRepository = invoiceRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _goodsReceiptRepository = goodsReceiptRepository;
        _auditRepository = auditRepository;
    }

    public async Task<SupplierInvoiceMatchResponse> MatchAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid matchedByUserId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId, companyId, invoiceId, cancellationToken)
            ?? throw new InvalidOperationException(
                "Supplier invoice was not found.");

        if (!invoice.PurchaseOrderId.HasValue)
            throw new InvalidOperationException(
                "Three-way matching requires a linked purchase order.");

        if (invoice.Status == SupplierInvoiceStatus.Matched)
            throw new InvalidOperationException(
                "This supplier invoice has already been fully matched.");

        if (invoice.Status != SupplierInvoiceStatus.Submitted &&
            invoice.Status != SupplierInvoiceStatus.UnderReview &&
            invoice.Status != SupplierInvoiceStatus.PartiallyMatched)
            throw new InvalidOperationException(
                "Only submitted, under-review, or partially matched invoices can be matched.");

        var purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(
            tenantId,
            companyId,
            invoice.PurchaseOrderId.Value,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "Linked purchase order was not found.");

        if (purchaseOrder.SupplierId != invoice.SupplierId)
            throw new InvalidOperationException(
                "Purchase order supplier does not match the invoice supplier.");

        if (!string.Equals(
            purchaseOrder.CurrencyCode,
            invoice.CurrencyCode,
            StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Purchase order and supplier invoice currencies do not match.");

        var receipts = await _goodsReceiptRepository.GetAllAsync(
            tenantId, companyId, cancellationToken);

        var postedReceipts = receipts
            .Where(x =>
                x.PurchaseOrderId == purchaseOrder.Id &&
                x.Status == "Posted")
            .ToList();

        var previousInvoices =
            await _invoiceRepository.GetByPurchaseOrderIdAsync(
                tenantId,
                companyId,
                purchaseOrder.Id,
                cancellationToken);

        var activePreviousInvoices = previousInvoices
            .Where(x =>
                x.Id != invoice.Id &&
                (x.Status == SupplierInvoiceStatus.Submitted ||
                 x.Status == SupplierInvoiceStatus.UnderReview ||
                 x.Status == SupplierInvoiceStatus.Matched ||
                 x.Status == SupplierInvoiceStatus.PartiallyMatched ||
                 x.Status == SupplierInvoiceStatus.Approved ||
                 x.Status == SupplierInvoiceStatus.Posted))
            .ToList();

        var results = new List<SupplierInvoiceMatchLineResponse>();
        var discrepancies = new List<string>();

        decimal expectedPurchaseOrderAmount = 0m;

        foreach (var invoiceLine in invoice.Lines)
        {
            if (!invoiceLine.PurchaseOrderLineId.HasValue)
            {
                discrepancies.Add(
                    $"Invoice line {invoiceLine.LineNumber} has no purchase order line reference.");
                continue;
            }

            var poLine = purchaseOrder.Lines.FirstOrDefault(
                x => x.Id == invoiceLine.PurchaseOrderLineId.Value);

            if (poLine is null)
            {
                discrepancies.Add(
                    $"Invoice line {invoiceLine.LineNumber} references an invalid purchase order line.");
                continue;
            }

            if (!poLine.InventoryItemId.HasValue ||
                poLine.InventoryItemId.Value != invoiceLine.InventoryItemId)
            {
                discrepancies.Add(
                    $"Invoice line {invoiceLine.LineNumber} has an inventory item mismatch.");
                continue;
            }

            var expectedSubtotal =
                invoiceLine.InvoicedQuantity * poLine.UnitPrice;

            var expectedDiscount =
                expectedSubtotal * poLine.DiscountPercentage / 100m;

            var expectedTaxable =
                expectedSubtotal - expectedDiscount;

            var expectedTax =
                expectedTaxable * poLine.TaxPercentage / 100m;

            expectedPurchaseOrderAmount +=
                expectedTaxable + expectedTax;

            var receivedQuantity = postedReceipts
                .SelectMany(x => x.Lines)
                .Where(x =>
                    x.PurchaseOrderLineId == poLine.Id &&
                    x.InventoryItemId == invoiceLine.InventoryItemId)
                .Sum(x => x.ReceivedQuantity);

            var previouslyInvoicedQuantity = activePreviousInvoices
                .SelectMany(x => x.Lines)
                .Where(x => x.PurchaseOrderLineId == poLine.Id)
                .Sum(x => x.InvoicedQuantity);

            var remainingReceivableQuantity =
                Math.Max(0m, receivedQuantity - previouslyInvoicedQuantity);

            var totalCurrentInvoicedQuantityForPoLine = invoice.Lines
                .Where(x => x.PurchaseOrderLineId == poLine.Id)
                .Sum(x => x.InvoicedQuantity);

            var quantityVariance =
                totalCurrentInvoicedQuantityForPoLine - remainingReceivableQuantity;

            var unitPriceVariance =
                invoiceLine.UnitPrice - poLine.UnitPrice;

            var isMatched =
                totalCurrentInvoicedQuantityForPoLine <= remainingReceivableQuantity &&
                unitPriceVariance == 0m &&
                invoiceLine.DiscountPercentage == poLine.DiscountPercentage &&
                invoiceLine.TaxPercentage == poLine.TaxPercentage;

            string? discrepancy = null;

            if (totalCurrentInvoicedQuantityForPoLine > remainingReceivableQuantity)
            {
                discrepancy =
                    "Invoiced quantity exceeds the remaining received quantity.";
            }
            else if (unitPriceVariance != 0m)
            {
                discrepancy =
                    "Invoice unit price differs from purchase order.";
            }
            else if (invoiceLine.DiscountPercentage != poLine.DiscountPercentage)
            {
                discrepancy =
                    "Invoice discount differs from purchase order.";
            }
            else if (invoiceLine.TaxPercentage != poLine.TaxPercentage)
            {
                discrepancy =
                    "Invoice tax rate differs from purchase order.";
            }

            if (!isMatched && discrepancy is not null)
            {
                discrepancies.Add(
                    $"Invoice line {invoiceLine.LineNumber}: {discrepancy}");
            }

            results.Add(new SupplierInvoiceMatchLineResponse(
                invoiceLine.Id,
                poLine.Id,
                invoiceLine.InventoryItemId.Value,
                poLine.OrderedQuantity,
                receivedQuantity,
                previouslyInvoicedQuantity,
                invoiceLine.InvoicedQuantity,
                remainingReceivableQuantity,
                poLine.UnitPrice,
                invoiceLine.UnitPrice,
                quantityVariance,
                unitPriceVariance,
                isMatched,
                discrepancy));
        }

        var matchedCount = results.Count(x => x.IsMatched);
        var unmatchedCount = invoice.Lines.Count - matchedCount;

        var isFullyMatched =
            results.Count == invoice.Lines.Count &&
            results.Count > 0 &&
            unmatchedCount == 0;

        var amountVariance =
            invoice.GrandTotal - expectedPurchaseOrderAmount;

        if (amountVariance != 0m)
        {
            discrepancies.Add(
                $"Invoice total differs from the expected purchase order amount by {amountVariance:N4} {invoice.CurrencyCode}.");
        }

        var response = new SupplierInvoiceMatchResponse(
            invoice.Id,
            invoice.InvoiceNumber,
            purchaseOrder.Id,
            purchaseOrder.PurchaseOrderNumber,
            invoice.CurrencyCode,
            invoice.GrandTotal,
            expectedPurchaseOrderAmount,
            amountVariance,
            isFullyMatched,
            matchedCount,
            unmatchedCount,
            DateTime.UtcNow,
            results,
            discrepancies);

        var audit = new SupplierInvoiceMatchingAudit(
            tenantId,
            companyId,
            invoice.Id,
            purchaseOrder.Id,
            invoice.InvoiceNumber,
            purchaseOrder.PurchaseOrderNumber,
            invoice.CurrencyCode,
            invoice.GrandTotal,
            expectedPurchaseOrderAmount,
            isFullyMatched,
            matchedCount,
            unmatchedCount,
            matchedByUserId);

        foreach (var line in response.Lines)
        {
            audit.AddLine(new SupplierInvoiceMatchingAuditLine(
                tenantId,
                companyId,
                audit.Id,
                line.SupplierInvoiceLineId,
                line.PurchaseOrderLineId,
                line.InventoryItemId,
                line.OrderedQuantity,
                line.ReceivedQuantity,
                line.PreviouslyInvoicedQuantity,
                line.CurrentInvoicedQuantity,
                line.RemainingReceivableQuantity,
                line.PurchaseOrderUnitPrice,
                line.InvoiceUnitPrice,
                line.QuantityVariance,
                line.UnitPriceVariance,
                line.IsMatched,
                line.Discrepancy));
        }

        if (invoice.Status == SupplierInvoiceStatus.Submitted)
        {
            invoice.MarkUnderReview();
        }

        if (isFullyMatched)
        {
            invoice.MarkMatched();
        }
        else
        {
            invoice.MarkPartiallyMatched();
        }

        await _auditRepository.AddAsync(audit, cancellationToken);
        await _auditRepository.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<IReadOnlyList<SupplierInvoiceMatchingAuditResponse>> GetMatchingHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid invoiceId,
            CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId, companyId, invoiceId, cancellationToken)
            ?? throw new InvalidOperationException(
                "Supplier invoice was not found.");

        var audits = await _auditRepository.GetByInvoiceIdAsync(
            tenantId, companyId, invoiceId, cancellationToken);

        return audits.Select(audit =>
            new SupplierInvoiceMatchingAuditResponse(
                audit.Id,
                audit.SupplierInvoiceId,
                audit.PurchaseOrderId,
                audit.InvoiceNumber,
                audit.PurchaseOrderNumber,
                audit.CurrencyCode,
                audit.InvoiceGrandTotal,
                audit.PurchaseOrderTotal,
                audit.TotalAmountVariance,
                audit.IsFullyMatched,
                audit.MatchedLineCount,
                audit.UnmatchedLineCount,
                audit.MatchedByUserId,
                audit.MatchedAtUtc,
                audit.Lines.Select(line =>
                    new SupplierInvoiceMatchLineResponse(
                        line.SupplierInvoiceLineId,
                        line.PurchaseOrderLineId,
                        line.InventoryItemId,
                        line.OrderedQuantity,
                        line.ReceivedQuantity,
                        line.PreviouslyInvoicedQuantity,
                        line.CurrentInvoicedQuantity,
                        line.RemainingReceivableQuantity,
                        line.PurchaseOrderUnitPrice,
                        line.InvoiceUnitPrice,
                        line.QuantityVariance,
                        line.UnitPriceVariance,
                        line.IsMatched,
                        line.Discrepancy))
                    .ToList()))
            .ToList();
    }


}